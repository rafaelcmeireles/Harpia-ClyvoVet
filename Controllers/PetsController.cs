using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClyvoVetApi.Data;
using ClyvoVetApi.Models;
using ClyvoVetApi.DTOs;

namespace ClyvoVetApi.Controllers
{
    /// <summary>
    /// Controller responsável pelo CRUD de Pets (animais de estimação).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PetsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PetsController(AppDbContext context)
        {
            _context = context;
        }

        // ==================== GET ====================

        /// <summary>
        /// Retorna todos os pets cadastrados.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Pet>>> GetAll()
        {
            var pets = await _context.Pets.ToListAsync();
            return Ok(pets);
        }

        /// <summary>
        /// Retorna um pet pelo seu ID.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Pet>> GetById(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Pet com ID {id} não encontrado." });

            return Ok(pet);
        }

        /// <summary>
        /// Retorna todos os pets de um Tutor específico.
        /// </summary>
        [HttpGet("tutor/{tutorId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Pet>>> GetByTutor(int tutorId)
        {
            var pets = await _context.Pets
                .Where(p => p.TutorId == tutorId)
                .ToListAsync();

            return Ok(pets);
        }

        /// <summary>
        /// Retorna todos os pets filtrados por espécie (ex: Cachorro, Gato).
        /// </summary>
        [HttpGet("species/{species}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Pet>>> GetBySpecies(string species)
        {
            var pets = await _context.Pets
                .Where(p => p.Species.ToLower() == species.ToLower())
                .ToListAsync();

            return Ok(pets);
        }

        /// <summary>
        /// Retorna todos os pets filtrados por raça.
        /// </summary>
        [HttpGet("breed/{breed}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Pet>>> GetByBreed(string breed)
        {
            var pets = await _context.Pets
                .Where(p => p.Breed != null && p.Breed.ToLower().Contains(breed.ToLower()))
                .ToListAsync();

            return Ok(pets);
        }

        /// <summary>
        /// Busca pets pelo nome (pesquisa parcial).
        /// </summary>
        [HttpGet("search/{name}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Pet>>> SearchByName(string name)
        {
            var pets = await _context.Pets
                .Where(p => p.Name.ToLower().Contains(name.ToLower()))
                .ToListAsync();

            return Ok(pets);
        }

        // ==================== POST ====================

        /// <summary>
        /// Cadastra um novo pet vinculado a um Tutor.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Pet>> Create([FromBody] CreatePetDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verificar se o tutor existe
            var tutor = await _context.Users.FindAsync(dto.TutorId);
            if (tutor == null)
                return BadRequest(new { message = $"Tutor com ID {dto.TutorId} não encontrado." });

            if (!tutor.Role.Equals("Tutor", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "O usuário informado não é um Tutor." });

            var pet = new Pet
            {
                Name = dto.Name,
                Species = dto.Species,
                Breed = dto.Breed,
                BirthDate = dto.BirthDate,
                WeightKg = dto.WeightKg,
                TutorId = dto.TutorId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = pet.Id }, pet);
        }

        // ==================== PUT ====================

        /// <summary>
        /// Atualiza os dados de um pet existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Pet>> Update(int id, [FromBody] UpdatePetDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Pet com ID {id} não encontrado." });

            pet.Name = dto.Name;
            pet.Species = dto.Species;
            pet.Breed = dto.Breed;
            pet.BirthDate = dto.BirthDate;
            pet.WeightKg = dto.WeightKg;

            await _context.SaveChangesAsync();
            return Ok(pet);
        }

        // ==================== DELETE ====================

        /// <summary>
        /// Remove um pet pelo ID.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound(new { message = $"Pet com ID {id} não encontrado." });

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}