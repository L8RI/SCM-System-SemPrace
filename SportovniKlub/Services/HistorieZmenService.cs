using ClosedXML.Excel;
using SportovniKlub.Interfaces;
using SportovniKlub.Interfaces.Services;
using SportovniKlub.Models;
using SportovniKlub.Repositories;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using System.Globalization;

namespace SportovniKlub.Services
{
    public class HistorieZmenService : IHistorieZmenService
    {
        private readonly IUnitOfWork _uow;
        private readonly HistorieZmenRepository _repository;

        public HistorieZmenService(
            IUnitOfWork uow,
            HistorieZmenRepository repository)
        {
            _uow = uow;
            _repository = repository;
        }

        public async Task<List<HistorieZmen>> GetAllHistorie()
        {
            return await _uow.ExecuteQuery(async () =>
            {
                return await _repository.GetAll();
            });
        }

        public async Task AddZaznam(HistorieZmen zaznam)
        {
            await _uow.Execute(async () =>
                await _repository.Add(zaznam));
        }

        public async Task ExportToExcelAsync(string filePath)
        {
            await Task.Run(async () =>
            {
                var historie = await _uow.ExecuteQuery(() =>
                    _repository.GetAll());

                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Historie změn");

                ws.Cell(1, 1).Value = "Tabulka";
                ws.Cell(1, 2).Value = "Operace";
                ws.Cell(1, 3).Value = "Datum";
                ws.Cell(1, 4).Value = "Uživatel";
                ws.Cell(1, 5).Value = "Staré hodnoty";
                ws.Cell(1, 6).Value = "Nové hodnoty";

                int row = 2;

                foreach (var h in historie)
                {
                    ws.Cell(row, 1).Value = h.Tabulka;
                    ws.Cell(row, 2).Value = h.Operace;
                    ws.Cell(row, 3).Value = h.Datum;
                    ws.Cell(row, 4).Value = h.Uzivatel;
                    ws.Cell(row, 5).Value = h.StareHodnoty;
                    ws.Cell(row, 6).Value = h.NoveHodnoty;

                    switch (h.Operace)
                    {
                        case "INSERT":
                            ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightGreen;
                            break;
                        case "UPDATE":
                            ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightYellow;
                            break;
                        case "DELETE":
                            ws.Row(row).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                            break;
                    }

                    row++;
                }

                ws.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            });
        }
    }
}
