using AuctionSystem.Domain.Services;
using AuctionSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AuctionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BidsController : ControllerBase
{
    private readonly BidService _bidService;

    public BidsController(BidService bidService) => _bidService = bidService;

    [HttpPost]
    public async Task<ActionResult<Bid>> PlaceBid([FromBody] PlaceBidRequest request)
    {
        var bid = await _bidService.PlaceBidAsync(request.LotId, request.BrokerId, request.Amount);
        return bid == null ? BadRequest("Cannot place bid on this lot") : Ok(bid);
    }

    [HttpGet("broker/{brokerId}")]
    public async Task<ActionResult<List<Bid>>> GetByBroker(int brokerId)
        => await _bidService.GetBidsByBrokerAsync(brokerId);

    [HttpPost("allocate")]
    public async Task<ActionResult<LotAllocation>> Allocate([FromBody] AllocateRequest request)
    {
        var allocation = await _bidService.AllocateLotAsync(
            request.LotId, request.BrokerId, request.BuyerId, request.Quantity, request.PricePerUnit);
        return allocation == null ? BadRequest("Cannot allocate this lot") : Ok(allocation);
    }

    [HttpGet("allocations/broker/{brokerId}")]
    public async Task<ActionResult<List<LotAllocation>>> GetAllocationsByBroker(int brokerId)
        => await _bidService.GetAllocationsByBrokerAsync(brokerId);

    [HttpGet("allocations/buyer/{buyerId}")]
    public async Task<ActionResult<List<LotAllocation>>> GetAllocationsByBuyer(int buyerId)
        => await _bidService.GetAllocationsByBuyerAsync(buyerId);
}

public record PlaceBidRequest(int LotId, int BrokerId, decimal Amount);
public record AllocateRequest(int LotId, int BrokerId, int BuyerId, int Quantity, decimal PricePerUnit);
