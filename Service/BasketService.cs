using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Concrats;
using Domain.Models.BasketModule;
using Domain.Models.Exceptions;
using Service_Abstraction;
using Shared.BasketModuleDto;

namespace Service
{
	public class BasketService : IBasketService
	{
		private readonly IBasketRepository _baskestRepository;
		private readonly IMapper _mapper;

		public BasketService(IBasketRepository baskestRepository, IMapper mapper)
		{
			this._baskestRepository = baskestRepository;
			this._mapper = mapper;
		}

		public async Task<bool> DeleteBasketAsync(string key)
		{
			  return await _baskestRepository.DeleteBasketAsync(key);
		}

		public async Task<BasketDto> GetBasketAsync(string key)
		{

		     var Basket=    await 	_baskestRepository.GetBasketAsync(key);
			if (Basket is not null)
			{
				var BasketMapper = _mapper.Map<CustomerBasket, BasketDto>(Basket);
				return BasketMapper;
			}
			else throw new   BasketNotFoundException(key);
		}

		public async Task<BasketDto> GetOrUpdateBasketAsync(BasketDto basketDto)
		{
			var CustomerBasket = _mapper.Map<BasketDto, CustomerBasket>(basketDto);
			var IsCreatedOrUpdated= await _baskestRepository.CreateOrUpdateBasketAsync(CustomerBasket);

			if (IsCreatedOrUpdated is not null)
			{
				return await GetBasketAsync(basketDto.Id);
			}

			else  throw new Exception("can not created or updated , try again later");
		
		}
	}
}
