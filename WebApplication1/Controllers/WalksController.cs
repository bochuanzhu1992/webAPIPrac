using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.Domain;
using WebApplication1.Models.DTO;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : Controller
    {
        private IMapper mapper { get; }
        public IWalkRepository WalkRepository { get; }

        public WalksController(IMapper mapper, IWalkRepository walkRepository)
        {
            mapper = mapper;
            WalkRepository = walkRepository;
        }

        [HttpPost] 
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
        {
            //map DTO to domain model
           var walkDomainModel = mapper.Map<Walk>(addWalkRequestDto);
           await WalkRepository.CreateAsync(walkDomainModel);
           return Ok(mapper.Map<WalkDto>(walkDomainModel));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          var walksDomainModel =  await WalkRepository.GetAll();
          return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
        }
    }
}
