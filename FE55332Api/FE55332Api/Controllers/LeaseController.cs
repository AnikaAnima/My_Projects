using AutoMapper;
using FE55332Api.Data;
using FE55332Api.Data.Entities;
using FE55332Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FE55332Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class LeaseController(RealStateDevDbContext _context, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var lease = _context.LeaseContracts.ToList();

            var dtos = _mapper.Map<List<LeaseDTO>>(lease);
            return Ok(dtos);
        }
        [HttpPost("Save")]
        public IActionResult Save(LeaseDTO lease)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var LeaseContracts = _mapper.Map<LeaseContract>(lease);


            if (_context.LeaseContracts.Any(e => e.Number == lease.Number ) == false)
            {
                _context.LeaseContracts.Add(LeaseContracts);
            }
            else
            {
                _context.LeaseContracts.Update(LeaseContracts);
            }
            _context.SaveChanges();
            return Ok(lease);
        }

        [HttpDelete("{Number}")]
        public IActionResult Delete(int number)
        {
            var leaseContract = _context.LeaseContracts.Find(number);
            if (leaseContract == null)
            {
                return NotFound("LeaseContract doesnot exist!");
            }
            _context.LeaseContracts.Remove(leaseContract);
            _context.SaveChanges();

            return Ok("LeaseContract Deleted Successfully!");

        }


    }
}
