using AutoMapper;
using GestionIT.Data.Entities;
using GestionIT.Model;

namespace GestionIT.Mappings;

public class GestionProfile : Profile
{
    public GestionProfile()
    {
        CreateMap<Persona, PersonaDto>();
        CreateMap<Ticket, TicketColaItemDto>();
        CreateMap<Ticket, TicketDto>();
        CreateMap<MensajeTicket, MensajeTicketDto>();
        CreateMap<AdjuntoTicket, AdjuntoTicketDto>();
    }
}
