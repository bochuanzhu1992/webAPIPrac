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

        //api/walks?filterOn =Name&filterQuery=Track&sortBy=Name&isAscending=true&pageNumer=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery
            , [FromQuery] string? sortBy, [FromQuery] bool? isAscending, [FromQuery] int pageNumber=1,
            [FromQuery] int pageSize =1000)
        {
            try
            {
                var walksDomainModel = await WalkRepository.GetAll(filterOn, filterQuery, sortBy, isAscending ?? true,
                    pageNumber, pageSize);

                throw new Exception("This is a test exception");
                return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //get walk by id
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomainModel = await WalkRepository.GetByIdAsync(id);
            if(walkDomainModel == null)
            {
                return NotFound();
            }
            //map domain model to DTO
            return Ok(mapper.Map<WalkDto>(walkDomainModel)); 
        }
        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateWalkRequestDto updateWalkRequestDto)
        {
            //Map DTO to Domain Model
            var walkDomainModel = mapper.Map<Walk>(updateWalkRequestDto);
            walkDomainModel = await WalkRepository.UpdateAsync(id, walkDomainModel);
            if(walkDomainModel == null)
            {
                return NotFound();
            }
            //map domain model to DTO
            return Ok(mapper.Map<WalkDto>(walkDomainModel));
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var deleteWalkDomainModel = await WalkRepository.DeleteAsync(id);
            if(deleteWalkDomainModel == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDto>(deleteWalkDomainModel));
        }
    }
}
 