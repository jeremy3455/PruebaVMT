using Application.Commons.Bases;
using Application.DTOs.Request.Persona;
using Application.DTOs.Response.Persona;
using AutoMapper;
using Domain.Entities;
using infrastructure.Commoms.Bases.Response;

namespace Application.Mappers
{
    public class PersonaMappingProfile : Profile
    {
        public PersonaMappingProfile()
        {
            CreateMap<Persona, PersonaResponseDTO>()
                .ReverseMap();

            CreateMap<BaseEntityResponse<Persona>, BaseEntityResponse<PersonaResponseDTO>>()
                .ReverseMap();

            CreateMap<PersonaRequestDTO, Persona>()
                .ReverseMap();

        }
    }
}
