using Aether.Crm.Domain.Models;
using Aether.Crm.Domain.ValueObjects;
namespace Aether.Crm.Infrastructure.Extensions;

public static class Initial
{
    public static List<ComponentDefinition> ComponentDefinitions =>
        new List<ComponentDefinition>()
        {
            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("11111111-1111-1111-1111-111111111111")),
                Name = "Таблица",
                Type = "antd.table",
                Category = "Данные",
                IsActive = true,
                DefaultLayoutJson = """{"span":16,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "columns": [
                    { "title": "Название", "dataIndex": "name" },
                    { "title": "Статус", "dataIndex": "status" }
                ],
                "pagination": { "pageSize": 5 },
                "size": "middle"
                }
                """,
                DefaultStylesJson = """{"padding":"16px","background":"#ffffff","borderType":"card"}""",
                DefaultDataSourceJson = """
                [
                { "key": "1", "name": "Пример записи", "status": "Active" }
                ]
                """
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("22222222-2222-2222-2222-222222222222")),
                Name = "KPI карточка",
                Type = "antd.statistic",
                Category = "Данные",
                IsActive = true,
                DefaultLayoutJson = """{"span":6,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "title": "Выручка",
                "value": 150000,
                "suffix": "₽"
                }
                """,
                DefaultStylesJson = """{"padding":"20px","background":"#ffffff","borderType":"card"}""",
                DefaultDataSourceJson = "[]"
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("33333333-3333-3333-3333-333333333333")),
                Name = "Гистограмма",
                Type = "chart.bar",
                Category = "Графики",
                IsActive = true,
                DefaultLayoutJson = """{"span":12,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "title": "Продажи по месяцам",
                "xAxis": "month",
                "yAxis": "value",
                "legend": { "position": "bottom" }
                }
                """,
                DefaultStylesJson = """{"padding":"20px","height":"400px","borderType":"card"}""",
                DefaultDataSourceJson = """
                [
                { "month": "Январь", "value": 120 },
                { "month": "Февраль", "value": 180 },
                { "month": "Март", "value": 150 }
                ]
                """
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("44444444-4444-4444-4444-444444444444")),
                Name = "Круговая диаграмма",
                Type = "chart.pie",
                Category = "Графики",
                IsActive = true,
                DefaultLayoutJson = """{"span":8,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "title": "Источники заявок",
                "xAxis": "category",
                "yAxis": "value",
                "legend": { "position": "bottom" }
                }
                """,
                DefaultStylesJson = """{"padding":"20px","height":"400px","borderType":"card"}""",
                DefaultDataSourceJson = """
                [
                { "category": "Сайт", "value": 40 },
                { "category": "Реклама", "value": 35 },
                { "category": "Партнёры", "value": 25 }
                ]
                """
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("55555555-5555-5555-5555-555555555555")),
                Name = "Линейный график",
                Type = "chart.line",
                Category = "Графики",
                IsActive = true,
                DefaultLayoutJson = """{"span":12,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "title": "Динамика продаж",
                "xAxis": "date",
                "yAxis": "value",
                "legend": { "position": "bottom" }
                }
                """,
                DefaultStylesJson = """{"padding":"20px","height":"400px","borderType":"card"}""",
                DefaultDataSourceJson = """
                [
                { "date": "01.01", "value": 100 },
                { "date": "02.01", "value": 140 },
                { "date": "03.01", "value": 120 }
                ]
                """
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("66666666-6666-6666-6666-666666666666")),
                Name = "Форма",
                Type = "antd.form",
                Category = "Формы",
                IsActive = true,
                DefaultLayoutJson = """{"span":12,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "fields": [
                    { "name": "name", "label": "Имя", "type": "input", "required": true },
                    { "name": "email", "label": "Email", "type": "input", "required": true }
                ],
                "submitButtonText": "Сохранить"
                }
                """,
                DefaultStylesJson = """{"padding":"20px","background":"#ffffff","borderType":"card"}""",
                DefaultDataSourceJson = "[]"
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("77777777-7777-7777-7777-777777777777")),
                Name = "Кнопка",
                Type = "antd.button",
                Category = "UI",
                IsActive = true,
                DefaultLayoutJson = """{"span":4,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "text": "Нажать",
                "buttonType": "primary",
                "size": "middle"
                }
                """,
                DefaultStylesJson = """{"margin":"8px"}""",
                DefaultDataSourceJson = "[]"
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("88888888-8888-8888-8888-888888888888")),
                Name = "Заголовок",
                Type = "antd.typography.title",
                Category = "UI",
                IsActive = true,
                DefaultLayoutJson = """{"span":24,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "text": "Новый заголовок",
                "level": 2,
                "showDivider": false
                }
                """,
                DefaultStylesJson = """{"marginBottom":"24px"}""",
                DefaultDataSourceJson = "[]"
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("99999999-9999-9999-9999-999999999999")),
                Name = "Текстовый блок",
                Type = "antd.typography.paragraph",
                Category = "UI",
                IsActive = true,
                DefaultLayoutJson = """{"span":24,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "text": "Описание или информационный текст"
                }
                """,
                DefaultStylesJson = """{"marginBottom":"16px"}""",
                DefaultDataSourceJson = "[]"
            },

            new ComponentDefinition
            {
                Id = ComponentDefinitionId.Of(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa")),
                Name = "Канбан доска",
                Type = "custom.kanban",
                Category = "Задачи",
                IsActive = true,
                DefaultLayoutJson = """{"span":24,"offset":0,"order":0}""",
                DefaultConfigJson = """
                {
                "columns": [
                    { "title": "Новые", "status": "new" },
                    { "title": "В работе", "status": "inProgress" },
                    { "title": "Готово", "status": "done" }
                ]
                }
                """,
                DefaultStylesJson = """{"padding":"16px","background":"#ffffff","borderType":"card"}""",
                DefaultDataSourceJson = """
                [
                { "id": "1", "title": "Позвонить клиенту", "status": "new" },
                { "id": "2", "title": "Подготовить договор", "status": "inProgress" }
                ]
                """
            }
        };
}