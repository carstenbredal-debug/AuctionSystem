using AuctionSystem.Domain.Services;
using AuctionSystem.Domain.Entities;
using AuctionSystem.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AuctionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuctionsController : ControllerBase
{
    private readonly AuctionService _service;

    public AuctionsController(AuctionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<Auction>>> GetAll()
        => await _service.GetAllAuctionsAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Auction>> Get(int id)
    {
        var auction = await _service.GetAuctionAsync(id);
        return auction == null ? NotFound() : Ok(auction);
    }

    [HttpPost]
    public async Task<ActionResult<Auction>> Create(Auction auction)
    {
        var created = await _service.CreateAuctionAsync(auction);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<Auction>> UpdateStatus(int id, [FromBody] AuctionStatus status)
    {
        var auction = await _service.UpdateStatusAsync(id, status);
        return auction == null ? NotFound() : Ok(auction);
    }

    [HttpGet("{auctionId}/lots")]
    public async Task<ActionResult<List<Lot>>> GetLots(int auctionId)
        => await _service.GetLotsByAuctionAsync(auctionId);

    [HttpPost("{auctionId}/lots")]
    public async Task<ActionResult<Lot>> AddLot(int auctionId, Lot lot)
    {
        var created = await _service.AddLotAsync(auctionId, lot);
        return CreatedAtAction(nameof(GetLot), new { id = created.Id }, created);
    }

    [HttpGet("lots/{id}")]
    public async Task<ActionResult<Lot>> GetLot(int id)
    {
        var lot = await _service.GetLotAsync(id);
        return lot == null ? NotFound() : Ok(lot);
    }

    [HttpPost("lots/{lotId}/hammer")]
    public async Task<ActionResult<Lot>> RecordHammer(int lotId, [FromBody] HammerRequest request)
    {
        var lot = await _service.RecordHammerPriceAsync(lotId, request.HammerPrice, request.WinningBrokerId);
        return lot == null ? NotFound() : Ok(lot);
    }
}

public record HammerRequest(decimal HammerPrice, int WinningBrokerId);
