using AuctionSystem.Domain.Data;
using AuctionSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrokersController : ControllerBase
{
    private readonly AuctionDbContext _db;

    public BrokersController(AuctionDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<Broker>>> GetAll()
        => await _db.Brokers.Include(b => b.Buyers).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Broker>> Get(int id)
    {
        var broker = await _db.Brokers.Include(b => b.Buyers).FirstOrDefaultAsync(b => b.Id == id);
        return broker == null ? NotFound() : Ok(broker);
    }

    [HttpPost]
    public async Task<ActionResult<Broker>> Create(Broker broker)
    {
        _db.Brokers.Add(broker);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = broker.Id }, broker);
    }

    [HttpPost("{brokerId}/buyers")]
    public async Task<ActionResult<Buyer>> AddBuyer(int brokerId, Buyer buyer)
    {
        buyer.BrokerId = brokerId;
        _db.Buyers.Add(buyer);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = buyer.Id }, buyer);
    }
}
