using AuctionSystem.Domain.Services;
using AuctionSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AuctionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettlementsController : ControllerBase
{
    private readonly SettlementService _service;

    public SettlementsController(SettlementService service) => _service = service;

    [HttpPost("invoices/generate")]
    public async Task<ActionResult<Invoice>> GenerateInvoice([FromBody] GenerateInvoiceRequest request)
    {
        var invoice = await _service.GenerateInvoiceAsync(request.AuctionId, request.BrokerId);
        return invoice == null ? BadRequest("No won lots for this broker in this auction") : Ok(invoice);
    }

    [HttpGet("invoices/broker/{brokerId}")]
    public async Task<ActionResult<List<Invoice>>> GetInvoicesByBroker(int brokerId)
        => await _service.GetInvoicesByBrokerAsync(brokerId);

    [HttpPut("invoices/{invoiceId}/paid")]
    public async Task<ActionResult<Invoice>> MarkPaid(int invoiceId)
    {
        var invoice = await _service.MarkInvoicePaidAsync(invoiceId);
        return invoice == null ? NotFound() : Ok(invoice);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Settlement>> CreateSettlement([FromBody] int lotId)
    {
        var settlement = await _service.CreateSettlementAsync(lotId);
        return settlement == null ? BadRequest("Cannot create settlement for this lot") : Ok(settlement);
    }

    [HttpGet("seller/{sellerId}")]
    public async Task<ActionResult<List<Settlement>>> GetByBroker(int sellerId)
        => await _service.GetSettlementsBySellerAsync(sellerId);

    [HttpPut("{settlementId}/complete")]
    public async Task<ActionResult<Settlement>> MarkComplete(int settlementId)
    {
        var settlement = await _service.MarkSettlementCompletedAsync(settlementId);
        return settlement == null ? NotFound() : Ok(settlement);
    }
}

public record GenerateInvoiceRequest(int AuctionId, int BrokerId);
