using AutoMapper;
using Home_API.Contracts.Models.Rooms;
using Home_API.Data.Models;
using Home_API.Data.Repo;
using Microsoft.AspNetCore.Mvc;

namespace Home_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomRepository _repository;
        private readonly IMapper _mapper;
        public RoomsController(IRoomRepository repository, IMapper mapper)
        {
            _mapper = mapper;
            _repository = repository;
        }

        //TODO: Задание - добавить метод на получение всех существующих комнат

        /// <summary>
        /// Добавление комнаты
        /// </summary>
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Add([FromBody] AddRoomRequest request)
        {
            var existingRoom = await _repository.GetRoomByName(request.Name);
            if (existingRoom == null)
            {
                var newRoom = _mapper.Map<AddRoomRequest, Room>(request);
                await _repository.AddRoom(newRoom);
                return StatusCode(201, $"Помещение {request.Name} добавлена!");
            }

            return StatusCode(409, $"Ошибка: Помещение {request.Name} уже существует.");
        }
    }
}
