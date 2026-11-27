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
    [Authorize(Roles = "Admin")]
    public class PropertyController(RealStateDevDbContext _context, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var properties = _context.Properties.ToList();

            var dtos = _mapper.Map<List<PropertyDTO>>(properties);
            return Ok(properties);
        }
        [HttpPost("Save")]
        public IActionResult Save(PropertyDTO property)
        {
            if (ModelState.IsValid == false)
            {
                return BadRequest(ModelState);
            }
            var properties = _mapper.Map<Property>(property);


            if (_context.Properties.Any(e => e.Code == property.Code) == false)
            {
                _context.Properties.Add(properties);
            }
            else
            {
                _context.Properties.Update(properties);
            }
            _context.SaveChanges();
            return Ok(property);
        }
        [HttpDelete("{code}")]
        public IActionResult Delete(int code)
        {
            var property = _context.Properties.Find(code);
            if (property == null)
            {
                return NotFound("Property doesnot exist!");
            }
            _context.Properties.Remove(property);
            _context.SaveChanges();

            return Ok("property Deleted Successfully!");

        }
    }
}
