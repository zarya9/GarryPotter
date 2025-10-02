using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using GirriPideras.Data;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;

namespace GirriPideras.Services;

public class ReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> GeneratePdfReportAsync(string filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым");

            var directory = System.IO.Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var wizards = await _context.Wizards
                .Include(w => w.Faculty)
                .Include(w => w.Vl)
                .ToListAsync();
            var missions = await _context.RustyMissions.ToListAsync();
            var ratings = await _context.Ratings.Include(r => r.Wizard).ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("ОТЧЕТ ХОГВАРТСА");
            sb.AppendLine($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine($"Всего волшебников: {wizards.Count}");
            var facultyGroups = wizards.GroupBy(w => w.Faculty?.Name ?? "Не указан")
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();
            sb.AppendLine("Распределение по факультетам:");
            foreach (var f in facultyGroups)
                sb.AppendLine($" - {f.Name}: {f.Count}");
            sb.AppendLine();
            sb.AppendLine($"Миссии (всего: {missions.Count})");
            var successRate = missions.Count > 0 ? (double)missions.Count(m => m.Success == true) / missions.Count * 100 : 0;
            sb.AppendLine($"Успешных миссий: {missions.Count(m => m.Success == true)} ({successRate:F1}%)");
            sb.AppendLine();
            var topRatings = ratings.OrderByDescending(r => r.Rating1).Take(10).ToList();
            if (topRatings.Any())
            {
                sb.AppendLine("Топ-10 рейтингов:");
                int i = 1;
                foreach (var r in topRatings)
                {
                    sb.AppendLine($" {i}. {r.Wizard?.Fname} {r.Wizard?.Name}: {r.Rating1} ({r.Reason})");
                    i++;
                }
            }

            using var writer = new iText.Kernel.Pdf.PdfWriter(filePath);
            using var pdf = new iText.Kernel.Pdf.PdfDocument(writer);
            var pageSize = iText.Kernel.Geom.PageSize.A4;
            var document = new iText.Layout.Document(pdf, pageSize);
            try
            {
                var fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
                var arialPath = Path.Combine(fontsDir, "arial.ttf");
                if (File.Exists(arialPath))
                {
                    var font = iText.Kernel.Font.PdfFontFactory.CreateFont(arialPath, iText.IO.Font.PdfEncodings.IDENTITY_H, pdf);
                    document.SetFont(font);
                }
            }
            catch { }

            var para = new iText.Layout.Element.Paragraph(sb.ToString()).SetFontSize(12);
            document.Add(para);
            document.Close();

            return filePath;
        }
        catch (Exception ex)
        {
            throw new Exception($"Ошибка при создании PDF отчета: {ex.Message}", ex);
        }
    }

    public async Task<string> GenerateCsvReportAsync(string filePath)
    {
        var wizards = await _context.Wizards
            .Include(w => w.Faculty)
            .Include(w => w.Vl)
            .ToListAsync();

        var missions = await _context.RustyMissions.ToListAsync();
        var ratings = await _context.Ratings
            .Include(r => r.Wizard)
            .ToListAsync();

        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(writer, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture));

        await csv.WriteRecordsAsync(wizards.Select(w => new
        {
            Id = w.IdWizard,
            Имя = w.Fname,
            Фамилия = w.Name,
            Факультет = w.Faculty?.Name ?? "Не указан",
            Лояльность = w.Vl?.Name ?? "Не указана",
            Наставник = w.Mentor?.Fname + " " + w.Mentor?.Name ?? "Не указан",
            Доступ_к_Ржавью = w.RustyAccess == true ? "Да" : "Нет",
            Темная_метка = w.DarkMark == true ? "Да" : "Нет"
        }));

        await csv.NextRecordAsync();
        await csv.NextRecordAsync();

        await csv.WriteRecordsAsync(missions.Select(m => new
        {
            Id = m.IdMission,
            Название = m.Title,
            Начальная_локация = m.StartLoc,
            Конечная_локация = m.EndLoc,
            Дата = m.Date.ToString(),
            Успешная = m.Success == true ? "Да" : "Нет"
        }));

        await csv.NextRecordAsync();
        await csv.NextRecordAsync();

        await csv.WriteRecordsAsync(ratings.Select(r => new
        {
            Id = r.IdRating,
            Волшебник = $"{r.Wizard?.Fname} {r.Wizard?.Name}",
            Рейтинг = r.Rating1,
            Причина = r.Reason,
            Дата = r.CalculatingAt?.ToString("dd.MM.yyyy") ?? "Не указана"
        }));

        return filePath;
    }

    public async Task<string> GenerateJsonReportAsync(string filePath)
    {
        var wizards = await _context.Wizards
            .Include(w => w.Faculty)
            .Include(w => w.Vl)
            .Include(w => w.Mentor)
            .ToListAsync();

        var missions = await _context.RustyMissions.ToListAsync();
        var ratings = await _context.Ratings
            .Include(r => r.Wizard)
            .ToListAsync();

        var payload = new
        {
            GeneratedAt = DateTime.Now,
            Wizards = wizards.Select(w => new
            {
                w.IdWizard,
                w.Fname,
                w.Name,
                Faculty = w.Faculty?.Name,
                Loyalty = w.Vl?.Name,
                Mentor = w.Mentor == null ? null : ($"{w.Mentor.Fname} {w.Mentor.Name}"),
                RustyAccess = w.RustyAccess == true,
                DarkMark = w.DarkMark == true
            }).ToList(),
            Missions = missions.Select(m => new
            {
                m.IdMission,
                m.Title,
                m.StartLoc,
                m.EndLoc,
                m.Date,
                Success = m.Success == true
            }).ToList(),
            Ratings = ratings.Select(r => new
            {
                r.IdRating,
                Wizard = r.Wizard == null ? null : ($"{r.Wizard.Fname} {r.Wizard.Name}"),
                r.Rating1,
                r.Reason,
                r.CalculatingAt
            }).ToList()
        };

        var options = new JsonSerializerOptions { WriteIndented = true };

        var directory = System.IO.Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        await File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(payload, options));
        return filePath;
    }

    public async Task<string> GenerateExcelReportAsync(string filePath)
    {
        var wizards = await _context.Wizards
            .Include(w => w.Faculty)
            .Include(w => w.Vl)
            .Include(w => w.Mentor)
            .ToListAsync();

        var missions = await _context.RustyMissions.ToListAsync();
        var ratings = await _context.Ratings
            .Include(r => r.Wizard)
            .ToListAsync();

        var directory = System.IO.Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        using var workbook = new XLWorkbook();

        var wsWizards = workbook.Worksheets.Add("Wizards");
        var wizardData = wizards.Select(w => new
        {
            Id = w.IdWizard,
            Имя = w.Fname,
            Фамилия = w.Name,
            Факультет = w.Faculty?.Name ?? "Не указан",
            Лояльность = w.Vl?.Name ?? "Не указана",
            Наставник = w.Mentor == null ? "Не указан" : ($"{w.Mentor.Fname} {w.Mentor.Name}"),
            Доступ_к_Ржавью = w.RustyAccess == true ? "Да" : "Нет",
            Темная_метка = w.DarkMark == true ? "Да" : "Нет"
        }).ToList();
        wsWizards.Cell(1, 1).InsertTable(wizardData);
        wsWizards.Columns().AdjustToContents();

        var wsMissions = workbook.Worksheets.Add("Missions");
        var missionData = missions.Select(m => new
        {
            Id = m.IdMission,
            Название = m.Title,
            Начальная_локация = m.StartLoc,
            Конечная_локация = m.EndLoc,
            Дата = m.Date.ToString(),
            Успешная = m.Success == true ? "Да" : "Нет"
        }).ToList();
        wsMissions.Cell(1, 1).InsertTable(missionData);
        wsMissions.Columns().AdjustToContents();

        var wsRatings = workbook.Worksheets.Add("Ratings");
        var ratingData = ratings.Select(r => new
        {
            Id = r.IdRating,
            Волшебник = r.Wizard == null ? "" : ($"{r.Wizard.Fname} {r.Wizard.Name}"),
            Рейтинг = r.Rating1,
            Причина = r.Reason,
            Дата = r.CalculatingAt?.ToString("dd.MM.yyyy") ?? "Не указана"
        }).ToList();
        wsRatings.Cell(1, 1).InsertTable(ratingData);
        wsRatings.Columns().AdjustToContents();

        workbook.SaveAs(filePath);
        return filePath;
    }

    public async Task<Dictionary<string, object>> GetReportDataAsync()
    {
        var wizards = await _context.Wizards
            .Include(w => w.Faculty)
            .Include(w => w.Vl)
            .ToListAsync();

        var missions = await _context.RustyMissions.ToListAsync();
        var ratings = await _context.Ratings
            .Include(r => r.Wizard)
            .ToListAsync();

        return new Dictionary<string, object>
        {
            ["TotalWizards"] = wizards.Count,
            ["TotalMissions"] = missions.Count,
            ["TotalRatings"] = ratings.Count,
            ["FacultyDistribution"] = wizards
                .GroupBy(w => w.Faculty?.Name ?? "Не указан")
                .Select(g => new { Faculty = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList(),
            ["LoyaltyDistribution"] = wizards
                .GroupBy(w => w.Vl?.Name ?? "Не указана")
                .Select(g => new { Loyalty = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList(),
            ["MissionSuccessRate"] = missions.Count > 0 ? (double)missions.Count(m => m.Success == true) / missions.Count * 100 : 0,
            ["TopRatings"] = ratings
                .OrderByDescending(r => r.Rating1)
                .Take(10)
                .Select(r => new { 
                    Wizard = $"{r.Wizard?.Fname} {r.Wizard?.Name}", 
                    Rating = r.Rating1,
                    Reason = r.Reason
                })
                .ToList()
        };
    }
}
