using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TicketService.Business.DTOs;
using TicketService.Entities.Concrete;

namespace TicketService.Business.Mappings
{
    public class TicketMappingProfile:Profile
    {
        public TicketMappingProfile()
        {
            // Venue
            CreateMap<Venue, VenueDto>();
            CreateMap<CreateVenueDto, Venue>();
            CreateMap<UpdateVenueDto, Venue>();

            // Event
            CreateMap<Event, EventDto>()
                .ForMember(dest => dest.VenueName, opt => opt.MapFrom(src => src.Venue.Name));
            CreateMap<CreateEventDto, Event>();
            CreateMap<UpdateEventDto, Event>();

            // Seat
            CreateMap<Seat, SeatDto>();
            CreateMap<CreateSeatDto, Seat>();
            CreateMap<UpdateSeatDto, Seat>();

            // Ticket
            CreateMap<Ticket, TicketDto>();
            CreateMap<CreateTicketDto, Ticket>();
            CreateMap<UpdateTicketDto, Ticket>();

            // TicketOrder
            CreateMap<TicketOrder, TicketOrderDto>();
            CreateMap<UpdateTicketOrderDto, TicketOrder>();
        }
              
    }
}
