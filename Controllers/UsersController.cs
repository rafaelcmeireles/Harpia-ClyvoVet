using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClyvoVetApi.Data;
using ClyvoVetApi.Models;
using ClyvoVetApi.DTOs;

namespace ClyvoVetApi.Controllers
{
    /// <summary>
    /// Controller responsável pelo CRUD de Usuários (Tutores e Veterinários).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // ==================== GET ====================

        /// <summary>
        /// Retorna todos os usuários cadastrados.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        /// <summary>
        /// Retorna um usuário pelo seu ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = $"Usuário com ID {id} não encontrado." });

            return Ok(user);
        }

        /// <summary>
        /// Retorna todos os usuários filtrados pelo papel (Role): 'Tutor' ou 'Veterinario'.
        /// </summary>
        [HttpGet("role/{role}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<User>>> GetByRole(string role)
        {
            var users = await _context.Users
                .Where(u => u.Role.ToLower() == role.ToLower())
                .ToListAsync();

            return Ok(users);
        }

        /// <summary>
        /// Retorna todos os usuários cujo nome contenha o termo informado.
        /// </summary>
        [HttpGet("search/{name}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<User>>> SearchByName(string name)
        {
            var users = await _context.Users
                .Where(u => u.Name.ToLower().Contains(name.ToLower()))
                .ToListAsync();

            return Ok(users);
        }

        /// <summary>
        /// Retorna um usuário pelo e-mail.
        /// </summary>
        [HttpGet("email/{email}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<User>> GetByEmail(string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

            if (user == null)
                return NotFound(new { message = $"Usuário com e-mail '{email}' não encontrado." });

            return Ok(user);
        }

        // ==================== POST ====================

        /// <summary>
        /// Cria um novo usuário (Tutor ou Veterinário).
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<User>> Create([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validação de Role
            var validRoles = new[] { "Tutor", "Veterinario" };
            if (!validRoles.Contains(dto.Role, StringComparer.OrdinalIgnoreCase))
                return BadRequest(new { message = "Role inválido. Use 'Tutor' ou 'Veterinario'." });

            // Verifica se o e-mail já está cadastrado
            var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());
            if (emailExists)
                return BadRequest(new { message = "Já existe um usuário com este e-mail." });

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Role = dto.Role,
                Phone = dto.Phone,
                Cpf = dto.Cpf,
                Crmv = dto.Crmv,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        // ==================== PUT ====================

        /// <summary>
        /// Atualiza os dados de um usuário existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<User>> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = $"Usuário com ID {id} não encontrado." });

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.Cpf = dto.Cpf;
            user.Crmv = dto.Crmv;

            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // ==================== DELETE ====================

        /// <summary>
        /// Remove um usuário pelo ID.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound(new { message = $"Usuário com ID {id} não encontrado." });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}