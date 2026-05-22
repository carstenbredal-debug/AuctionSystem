using AuctionSystem.Domain.Services;
using AuctionSystem.Domain.Data;
using AuctionSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellersController : ControllerBase
{
    private readonly AuctionDbContext _db;
    private readonly AuctionService _auctionService;

    public SellersController(AuctionDbContext db, AuctionService auctionService)
    {
        _db = db;
        _auctionService = auctionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Seller>>> GetAll()
        => await _db.Sellers.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Seller>> Get(int id)
    {
        var seller = await _db.Sellers.FirstOrDefaultAsync(s => s.Id == id);
        return seller == null ? NotFound() : Ok(seller);
    }

    [HttpPost]
    public async Task<ActionResult<Seller>> Create(Seller seller)
    {
        _db.Sellers.Add(seller);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = seller.Id }, seller);
    }

    [HttpGet("{sellerId}/lots")]
    public async Task<ActionResult<List<Lot>>> GetLots(int sellerId)
        => await _auctionService.GetLotsBySellerAsync(sellerId);
}
