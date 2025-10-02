-- Скрипт для заполнения данных лояльности к Воландеморту
USE GarriPider;

-- Очищаем существующие данные
DELETE FROM VolandemortLoyality;

-- Добавляем типы лояльности
INSERT INTO VolandemortLoyality (Id_VL, Name) VALUES 
(1, N'Союзник Воландеморта'),
(2, N'Противник Воландеморта'),
(3, N'Нейтральный');

-- Обновляем лояльность для существующих волшебников
-- Союзники Воландеморта (Vlid = 1)
UPDATE Wizard SET VLId = 1 WHERE FName IN (N'Peter', N'Sirius', N'Bellatrix', N'Lucius', N'Narcissa');

-- Противники Воландеморта (Vlid = 2)  
UPDATE Wizard SET VLId = 2 WHERE FName IN (N'Remus', N'Cedric', N'Harry', N'Hermione', N'Ron');

-- Нейтральные (Vlid = 3)
UPDATE Wizard SET VLId = 3 WHERE VLId IS NULL;

-- Проверяем результат
SELECT 
    vl.Name as LoyaltyType,
    COUNT(w.Id_Wizard) as WizardsCount
FROM VolandemortLoyality vl
LEFT JOIN Wizard w ON vl.Id_VL = w.VLId
GROUP BY vl.Id_VL, vl.Name
ORDER BY vl.Id_VL;

