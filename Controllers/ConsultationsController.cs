using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClyvoVetApi.Data;
using ClyvoVetApi.Models;
using ClyvoVetApi.DTOs;

namespace ClyvoVetApi.Controllers
{
    /// <summary>
    /// Controller responsável pelo CRUD de Consultas Veterinárias.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ConsultationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ConsultationsController(AppDbContext context)
        {
            _context = context;
        }

        // ==================== GET ====================

        /// <summary>
        /// Retorna todas as consultas cadastradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetAll()
        {
            var consultations = await _context.Consultations.ToListAsync();
            return Ok(consultations);
        }

        /// <summary>
        /// Retorna uma consulta pelo seu ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Consultation>> GetById(int id)
        {
            var consultation = await _context.Consultations.FindAsync(id);
            if (consultation == null)
                return NotFound(new { message = $"Consulta com ID {id} não encontrada." });

            return Ok(consultation);
        }

        /// <summary>
        /// Retorna todas as consultas de um pet específico.
        /// </summary>
        [HttpGet("pet/{petId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetByPet(int petId)
        {
            var consultations = await _context.Consultations
                .Where(c => c.PetId == petId)
                .OrderByDescending(c => c.ConsultationDate)
                .ToListAsync();

            return Ok(consultations);
        }

        /// <summary>
        /// Retorna todas as consultas de um veterinário específico.
        /// </summary>
        [HttpGet("vet/{vetId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetByVet(int vetId)
        {
            var consultations = await _context.Consultations
                .Where(c => c.VetId == vetId)
                .OrderByDescending(c => c.ConsultationDate)
                .ToListAsync();

            return Ok(consultations);
        }

        /// <summary>
        /// Retorna todas as consultas filtradas pelo status (Agendada, Realizada, Cancelada).
        /// </summary>
        [HttpGet("status/{status}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetByStatus(string status)
        {
            var consultations = await _context.Consultations
                .Where(c => c.Status.ToLower() == status.ToLower())
                .OrderByDescending(c => c.ConsultationDate)
                .ToListAsync();

            return Ok(consultations);
        }

        /// <summary>
        /// Retorna todas as consultas dentro de um intervalo de datas.
        /// </summary>
        [HttpGet("period")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetByPeriod(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            if (startDate > endDate)
                return BadRequest(new { message = "A data de início deve ser anterior à data de fim." });

            var consultations = await _context.Consultations
                .Where(c => c.ConsultationDate >= startDate && c.ConsultationDate <= endDate)
                .OrderByDescending(c => c.ConsultationDate)
                .ToListAsync();

            return Ok(consultations);
        }

        // ==================== POST ====================

        /// <summary>
        /// Agenda uma nova consulta veterinária.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Consultation>> Create([FromBody] CreateConsultationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar se o pet existe
            var pet = await _context.Pets.FindAsync(dto.PetId);
            if (pet == null)
                return BadRequest(new { message = $"Pet com ID {dto.PetId} não encontrado." });

            // Verificar se o veterinário existe e é de fato Veterinário
            var vet = await _context.Users.FindAsync(dto.VetId);
            if (vet == null)
                return BadRequest(new { message = $"Veterinário com ID {dto.VetId} não encontrado." });

            if (!vet.Role.Equals("Veterinario", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "O usuário informado não é um Veterinário." });

            var consultation = new Consultation
            {
                PetId = dto.PetId,
                VetId = dto.VetId,
                ConsultationDate = dto.ConsultationDate,
                Description = dto.Description,
                Prescription = dto.Prescription,
                Status = "Agendada",
                CreatedAt = DateTime.UtcNow
            };

            _context.Consultations.Add(consultation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = consultation.Id }, consultation);
        }

        // ==================== PUT ====================

        /// <summary>
        /// Atualiza os dados de uma consulta existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Consultation>> Update(int id, [FromBody] UpdateConsultationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var consultation = await _context.Consultations.FindAsync(id);
            if (consultation == null)
                return NotFound(new { message = $"Consulta com ID {id} não encontrada." });

            consultation.ConsultationDate = dto.ConsultationDate;
            consultation.Description = dto.Description;
            consultation.Prescription = dto.Prescription;

            if (!string.IsNullOrWhiteSpace(dto.Status))
            {
                var validStatuses = new[] { "Agendada", "Realizada", "Cancelada" };
                if (!validStatuses.Contains(dto.Status, StringComparer.OrdinalIgnoreCase))
                    return BadRequest(new { message = "Status inválido. Use 'Agendada', 'Realizada' ou 'Cancelada'." });

                consultation.Status = dto.Status;
            }

            await _context.SaveChangesAsync();
            return Ok(consultation);
        }

        // ==================== DELETE ====================

        /// <summary>
        /// Remove uma consulta pelo ID.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var consultation = await _context.Consultations.FindAsync(id);
            if (consultation == null)
                return NotFound(new { message = $"Consulta com ID {id} não encontrada." });

            _context.Consultations.Remove(consultation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}