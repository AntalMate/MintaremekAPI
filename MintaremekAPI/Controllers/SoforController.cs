using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Experimental;
using MintaremekAPI.DTOs;
using MintaremekAPI.Models;

namespace MintaremekAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoforController : ControllerBase
    {
        private FlottaContext _context;

        public SoforController(FlottaContext context)
        {
            _context = context;
        }


        [Authorize(Roles ="Admin")]
        [HttpGet("Sofor")]

        public IActionResult GetAll()
        {
            try
            {
                var eredmeny = _context.Sofors.ToList();
                return Ok(eredmeny);
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("Sofor/{id}")]

        public IActionResult GetById( int id)
        {
            try
            {
                var eredmeny = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (eredmeny == null) {
                    return NotFound("Hiányzó azonosító "+id);
                }



                return Ok(eredmeny);
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("Sofor")]
        public IActionResult Post(Sofor ujSofor)
        {
            try
            {
               
                if (ujSofor == null)
                {
                    return BadRequest("Hiányzó adatok");
                }
                _context.Sofors.Add(ujSofor);
                _context.SaveChanges();
                return Ok("Sikeres rögzítés");
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("Sofor/{id}")]
        public IActionResult Put(Sofor ujSofor, int id)
        {
            try
            {
                if (id != ujSofor.Id)
                {
                    return BadRequest("Eltérő azonosító");
                }
                var eredmeny = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (eredmeny == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
                }
                _context.ChangeTracker.Clear();
                _context.Sofors.Update(ujSofor);
                _context.SaveChanges();
                return Ok("Sikeres módosítás");
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var eredmeny = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (eredmeny == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
                }
                _context.ChangeTracker.Clear();
                _context.Sofors.Remove(eredmeny);
                _context.SaveChanges();


                return Ok("Sikeres törlés");
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("Kikuldetesek/{id}")]
        public IActionResult GetAllDTO(int id)
        {
            try
            {
                var sofor = _context.Sofors.FirstOrDefault(s => s.Id == id);
                if (sofor == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
                }
                var result=_context.Kikuldottjarmus.Include(s => s.Kikuldetes).Include(s=>s.SoforNavigation).Where(s=>s.Sofor==id).Select(s=>new KikuldetesekDTO
                {
                    Id=s.Id,
                    Name=s.SoforNavigation.Name,
                    Celja=s.Kikuldetes.Celja,
                    Kezdes=s.Kikuldetes.Kezdes
                }).ToList();


                return Ok(result);


            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }
    }
}
