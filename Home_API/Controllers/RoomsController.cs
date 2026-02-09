using AutoMapper;
using Home_API.Contracts.Models.Rooms;
using Home_API.Data.Models;
using Home_API.Data.QueryData;
using Home_API.Data.Repo;
using Microsoft.AspNetCore.Mvc;

namespace Home_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomRepository _rooms;
        private readonly IMapper _mapper;
        public RoomsController(IRoomRepository rooms, IMapper mapper)
        {
            _mapper = mapper;
            _rooms = rooms;
        }

        //TODO: Задание - добавить метод на получение всех существующих комнат

        /// <summary>
        /// Добавление комнаты
        /// </summary>
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Add([FromBody] AddRoomRequest request)
        {
            var existingRoom = await _rooms.GetRoomByName(request.Name);
            if (existingRoom == null)
            {
                var newRoom = _mapper.Map<AddRoomRequest, Room>(request);
                await _rooms.AddRoom(newRoom);
                return StatusCode(201, $"Помещение {request.Name} добавлена!");
            }

            return StatusCode(409, $"Ошибка: Помещение {request.Name} уже существует.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoomQueryData request)
        {
            
            var room = await _rooms.GetRoomById(id);
            if (room == null)
                return StatusCode(400, "Комната с указанным ID не найдена");

            if (request.newName != null)
                room.Name = request.newName;

            if (request.newArea != 0)
                room.Area = request.newArea;

            if (request.newGasConnected != room.GasConnected)
                room.GasConnected = request.newGasConnected;

            if (request.newVoltage != 0)
                room.Voltage = request.newVoltage;
            
            await _rooms.Update(room);

            return StatusCode(200, "Комната обновлена успешно");
        }
    }
}
