-- Скрипт для заполнения БД миссиями на Ржавье
-- Миссии на Ржавье - это те, которые отображаются на карте

USE GirriPiderasDB;
GO

-- Очищаем существующие миссии
DELETE FROM MissionParticipants;
DELETE FROM RustyMission;

-- Добавляем миссии на Ржавье с координатами для карты
INSERT INTO RustyMission (Title, StartLoc, EndLoc, Date, Success) VALUES
(N'Спасение Гарри из дома Дурслей', N'400,200', N'500,300', '2024-01-15', 1),
(N'Доставка письма Хагриду', N'300,150', N'350,200', '2024-01-20', 1),
(N'Патрулирование Хогсмида', N'250,300', N'300,350', '2024-01-25', 0),
(N'Поиск артефактов в Запретном лесу', N'200,400', N'250,450', '2024-02-01', 1),
(N'Эвакуация маглов из Лондона', N'500,100', N'600,150', '2024-02-05', 1),
(N'Защита Министерства магии', N'450,250', N'500,300', '2024-02-10', 0),
(N'Доставка припасов в Норвегию', N'100,500', N'150,550', '2024-02-15', 1),
(N'Разведка в Дурмстранге', N'600,400', N'650,450', '2024-02-20', 1),
(N'Спасение маглов из подземки', N'350,100', N'400,150', '2024-02-25', 0),
(N'Доставка зелья в больницу Святого Мунго', N'300,200', N'350,250', '2024-03-01', 1),
(N'Патрулирование Диагон-аллеи', N'400,300', N'450,350', '2024-03-05', 1),
(N'Поиск беглых Пожирателей смерти', N'150,200', N'200,250', '2024-03-10', 0),
(N'Доставка сообщения в Академию Бобатон', N'700,300', N'750,350', '2024-03-15', 1),
(N'Эвакуация из Годриковой впадины', N'100,100', N'150,150', '2024-03-20', 1),
(N'Защита Косого переулка', N'450,200', N'500,250', '2024-03-25', 0),
(N'Доставка зелья в Азкабан', N'200,600', N'250,650', '2024-03-30', 1),
(N'Патрулирование Хогвартса', N'300,350', N'350,400', '2024-04-01', 1),
(N'Поиск артефактов в Гринготтсе', N'500,400', N'550,450', '2024-04-05', 0),
(N'Спасение маглов из Тисовой улицы', N'400,150', N'450,200', '2024-04-10', 1),
(N'Доставка припасов в Шотландию', N'100,300', N'150,350', '2024-04-15', 1);

-- Добавляем участников миссий (связываем волшебников с миссиями)
-- Получаем ID волшебников и миссий для связывания
DECLARE @Wizard1 INT = (SELECT TOP 1 IdWizard FROM Wizards WHERE Fname = N'Гарри');
DECLARE @Wizard2 INT = (SELECT TOP 1 IdWizard FROM Wizards WHERE Fname = N'Гермиона');
DECLARE @Wizard3 INT = (SELECT TOP 1 IdWizard FROM Wizards WHERE Fname = N'Рон');
DECLARE @Wizard4 INT = (SELECT TOP 1 IdWizard FROM Wizards WHERE Fname = N'Невилл');
DECLARE @Wizard5 INT = (SELECT TOP 1 IdWizard FROM Wizards WHERE Fname = N'Луна');

DECLARE @Mission1 INT = (SELECT TOP 1 Id FROM RustyMission WHERE Title = N'Спасение Гарри из дома Дурслей');
DECLARE @Mission2 INT = (SELECT TOP 1 Id FROM RustyMission WHERE Title = N'Доставка письма Хагриду');
DECLARE @Mission3 INT = (SELECT TOP 1 Id FROM RustyMission WHERE Title = N'Патрулирование Хогсмида');
DECLARE @Mission4 INT = (SELECT TOP 1 Id FROM RustyMission WHERE Title = N'Поиск артефактов в Запретном лесу');
DECLARE @Mission5 INT = (SELECT TOP 1 Id FROM RustyMission WHERE Title = N'Эвакуация маглов из Лондона');

-- Получаем ID ролей в миссиях
DECLARE @LeaderRole INT = (SELECT TOP 1 Id FROM MissionRoles WHERE Name = N'Лидер');
DECLARE @MemberRole INT = (SELECT TOP 1 Id FROM MissionRoles WHERE Name = N'Участник');

-- Добавляем участников миссий
INSERT INTO MissionParticipants (MissionId, WizardId, RoleId) VALUES
(@Mission1, @Wizard1, @LeaderRole),
(@Mission1, @Wizard2, @MemberRole),
(@Mission1, @Wizard3, @MemberRole),

(@Mission2, @Wizard2, @LeaderRole),
(@Mission2, @Wizard1, @MemberRole),

(@Mission3, @Wizard3, @LeaderRole),
(@Mission3, @Wizard4, @MemberRole),

(@Mission4, @Wizard4, @LeaderRole),
(@Mission4, @Wizard5, @MemberRole),

(@Mission5, @Wizard1, @LeaderRole),
(@Mission5, @Wizard2, @MemberRole),
(@Mission5, @Wizard3, @MemberRole),
(@Mission5, @Wizard4, @MemberRole);

PRINT N'Миссии на Ржавье успешно добавлены в базу данных!';
PRINT N'Добавлено: 20 миссий с координатами для карты';
PRINT N'Добавлено: 12 участников миссий';
