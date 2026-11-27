using AutoMapper;
using LR_3.DTOs;
using LR_3.Models;

namespace Lab_3_Mia.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Автомобіль: DTO <-> Модель
        CreateMap<CreateCarDto, Car>();
        CreateMap<UpdateCarDto, Car>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));
        CreateMap<Car, CarResponseDto>();

        // Клієнт: DTO <-> Модель
        CreateMap<CreateClientDto, Client>();
        CreateMap<UpdateClientDto, Client>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));
        CreateMap<Client, ClientResponseDto>();

        // Договір та бізнес-операції: DTO <-> Модель
        CreateMap<RentRequestDto, CarContract>();
        CreateMap<ReturnRequestDto, CarContract>();
        CreateMap<UpdateCarContractDto, CarContract>()
            .ForAllMembers(opts => opts.Condition((_, _, srcMember) => srcMember != null));
        CreateMap<CarContract, CarContractResponseDto>();
    }
}