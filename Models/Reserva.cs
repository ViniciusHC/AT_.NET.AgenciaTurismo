using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }

        [Required(ErrorMessage = "Informe a data da reserva.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data da Reserva")]
        public DateTime DataReserva { get; set; }

        public async Task<string?> ValidarAsync(ApplicationDbContext db)
        {

            var pacote = await db.PacotesTuristicos.FirstOrDefaultAsync(p => p.Id == PacoteTuristicoId);
            if (pacote == null) return "Pacote não encontrado.";


            if (pacote.DataInicio.Date <= DateTime.Today)
                return "Este pacote não está mais disponível (data passada).";

            var jaExiste = await db.Reservas
                .AnyAsync(r => r.ClienteId == ClienteId && r.PacoteTuristicoId == PacoteTuristicoId);
            if (jaExiste)
                return "Você já possui uma reserva para este pacote.";

            var reservasDoPacote = await db.Reservas
                .CountAsync(r => r.PacoteTuristicoId == PacoteTuristicoId);
            var vagasRestantes = pacote.CapacidadeMaxima - reservasDoPacote;

            if (vagasRestantes <= 0)
                return "Capacidade esgotada para este pacote.";

            return null;
        }

    }
}
