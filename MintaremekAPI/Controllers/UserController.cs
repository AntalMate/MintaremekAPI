using Argon2Sharp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MintaremekAPI.DTOs;
using MintaremekAPI.Models;

namespace MintaremekAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private FlottaContext _context;

        public UserController(FlottaContext context)
        {
            _context = context;
        }

        [HttpGet("User")]
        public IActionResult GetAllUser()
        {
            try
            {
                var eredmeny = _context.Users.ToList();
                return Ok(eredmeny);
            }
            catch (Exception ex)
            {
                {
                    return StatusCode(500, ex.Message);
                }
            }
        }

        [HttpGet("User/{id}")]
        public IActionResult GetByIdUser(int id)
        {
            
            try
            {
                var eredmeny = _context.Users.FirstOrDefault(s => s.Id == id);
                if (eredmeny == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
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
        [HttpPost("User")]
        public IActionResult Post(User ujUser)
        {
            try
            {

                if (ujUser == null)
                {
                    return BadRequest("Hiányzó adatok");
                }
                _context.Users.Add(ujUser);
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
        [HttpPut("User/{id}")]
        public IActionResult Put(int id, UserUpdateDTO dto)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(s=> s.Id==id);
                if (user == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
                }

                user.Name = dto.Name;
                user.LoginName = dto.LoginName;
                user.Status = dto.Status;
                user.Active = dto.Active;
                user.Address = dto.Address;
                user.Email = dto.Email;
                user.Phone = dto.Phone;
                user.Image = dto.Image;
                user.Permission = dto.Permission;
                _context.SaveChanges();
                return Ok("Sikeres módosítás");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("User/ChPwd/{id}")]
        public IActionResult ChPwd(int id, ChPwdDTO dto)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(s=>s.Id==id);
                if (user == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
                }

                user.Hash = Argon2PhcFormat.HashToPhcStringWithAutoSalt(dto.Hash);

                _context.SaveChanges();
                return Ok("Sikeres jelszómódosítás");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var eredmeny = _context.Users.FirstOrDefault(s => s.Id == id);
                if (eredmeny == null)
                {
                    return NotFound("Hiányzó azonosító " + id);
                }
                _context.ChangeTracker.Clear();
                _context.Users.Remove(eredmeny);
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
    }
}

