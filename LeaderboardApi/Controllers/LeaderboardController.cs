using Microsoft.AspNetCore.Mvc;
using LeaderboardApi.Models;
using LeaderboardApi.Services;

namespace LeaderboardApi.Controllers
{
    [ApiController]
    [Route("api/leaderboard")]
    public class LeaderboardController : ControllerBase
    {
        private readonly ILeaderboardService _service;

        public LeaderboardController(ILeaderboardService service)
        {
            _service = service;
        }

        [HttpPost("employee")]
        public IActionResult CreateEmployee([FromBody] string name)
        {
            try
            {
                var e = _service.CreateEmployee(name);
                return Ok(e);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("event")]
        public IActionResult CreateEvent([FromBody] string name)
        {
            try
            {
                var ev = _service.CreateEvent(name);
                return Ok(ev);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("activity")]
        public IActionResult CreateActivity([FromBody] string name)
        {
            try
            {
                var a = _service.CreateActivity(name);
                return Ok(a);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("result")]
        public IActionResult AddResult([FromBody] ActivityResult result)
        {
            try
            {
                _service.AddActivityResult(result);
                return Ok();
            }
            catch (ArgumentOutOfRangeException ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("top/{eventId:int}")]
        public IActionResult GetTop(int eventId)
        {
            var top = _service.GetTopScorers(eventId, 10);
            return Ok(top.Select(t => new { t.Employee.Id, t.Employee.Name, t.TotalScore }));
        }

        [HttpGet("top/activity/{eventId:int}/{activityId:int}")]
        public IActionResult GetTopByActivity(int eventId, int activityId)
        {
            var top = _service.GetTopScorersByActivity(eventId, activityId, 5);
            return Ok(top.Select(t => new { t.Employee.Id, t.Employee.Name, t.Score }));
        }

        [HttpGet("winner/{eventId:int}")]
        public IActionResult GetWinner(int eventId)
        {
            var w = _service.GetWinner(eventId);
            if (w == null) return NotFound();
            return Ok(w);
        }

        [HttpGet("fastest/{eventId:int}")]
        public IActionResult GetFastest(int eventId)
        {
            var f = _service.GetFastestFinisher(eventId);
            if (f == null) return NotFound();
            return Ok(f);
        }
    }
}
