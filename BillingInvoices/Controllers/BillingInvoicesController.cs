using Microsoft.AspNetCore.Mvc;

namespace MpanContractAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingInvoicesController : ControllerBase
{
    private static readonly List<BillingInvoiceDto> Invoices =
    [
        new BillingInvoiceDto
        {
            InvoiceId = 1,
            InvoiceNumber = "INV-2026-001",
            CustomerName = "ABC Manufacturing Ltd",
            AccountCode = "ACC1001",
            Mpan = "1234567890123",
            BillingMonth = "2026-05",
            TotalAmount = 43125.50m,
            InvoiceStatus = "Generated"
        },
        new BillingInvoiceDto
        {
            InvoiceId = 2,
            InvoiceNumber = "INV-2026-002",
            CustomerName = "XYZ Industries Ltd",
            AccountCode = "ACC1002",
            Mpan = "9876543210987",
            BillingMonth = "2026-05",
            TotalAmount = 28900.75m,
            InvoiceStatus = "Pending"
        },
        new BillingInvoiceDto
        {
            InvoiceId = 3,
            InvoiceNumber = "INV-2026-003",
            CustomerName = "Voltx Power Ltd",
            AccountCode = "ACC1001",
            Mpan = "1111222233334",
            BillingMonth = "2026-06",
            TotalAmount = 51000.00m,
            InvoiceStatus = "Generated"
        },
        new BillingInvoiceDto
        {
            InvoiceId = 4,
            InvoiceNumber = "INV-2026-004",
            CustomerName = "Dyce Energy",
            AccountCode = "ACC1003",
            Mpan = "5555666677778",
            BillingMonth = "2026-06",
            TotalAmount = 17500.25m,
            InvoiceStatus = "Failed"
        }
    ];

    [HttpGet]
    public ActionResult<List<BillingInvoiceDto>> GetInvoices(
        [FromQuery] string? accountCode,
        [FromQuery] string? status,
        [FromQuery] string? billingMonth)
    {
        var result = Invoices.AsQueryable();

        if (!string.IsNullOrWhiteSpace(accountCode))
        {
            result = result.Where(invoice =>
                invoice.AccountCode.Equals(accountCode, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            result = result.Where(invoice =>
                invoice.InvoiceStatus.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(billingMonth))
        {
            result = result.Where(invoice =>
                invoice.BillingMonth.Equals(billingMonth, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(result.ToList());
    }

    [HttpGet("{id:int}")]
    public ActionResult<BillingInvoiceDto> GetInvoiceById(int id)
    {
        var invoice = Invoices.FirstOrDefault(invoice => invoice.InvoiceId == id);

        if (invoice is null)
        {
            return NotFound($"Invoice with ID {id} was not found.");
        }

        return Ok(invoice);
    }
}

public class BillingInvoiceDto
{
    public int InvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string AccountCode { get; set; } = string.Empty;

    public string Mpan { get; set; } = string.Empty;

    public string BillingMonth { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string InvoiceStatus { get; set; } = string.Empty;
}