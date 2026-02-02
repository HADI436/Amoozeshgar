using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using TicketModule.Core.DTOs.Tickets;
using TicketModule.Data.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace BlogModule
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<CreateTicketCommand, Ticket>().ReverseMap();
            CreateMap<TicketDto, Ticket>().ReverseMap();
            CreateMap<TicketMessageDto, TicketMessage>().ReverseMap();
        }
    }
}
