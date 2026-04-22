using System.Collections.Generic;
using SportsAnalytics.Core.Services;
using SportsAnalytics.Models.Entities;
using SportsAnalytics.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SportsAnalytics.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly TeamService _teamService;

        public TeamController(TeamService teamService)
        {
            _teamService = teamService;
        }

        // GET: api/team
        [HttpGet]
        public IActionResult GetTeams()
        {
            return Ok(_teamService.GetTeams());
        }

        // GET: api/team/{id}/winrate
        [HttpGet("{id}/winrate")]
        public IActionResult GetWinRate(int id)
        {
            var rate = _teamService.GetWinRate(id);
            return Ok(new { TeamId = id, WinRate = rate });
        }

        // GET: api/team/{id}/last5
        [HttpGet("{id}/last5")]
        public IActionResult GetLast5Matches(int id)
        {
            var trend = _teamService.GetLast5MatchesScores(id);
            return Ok(trend);
        }

        // POST: api/team
        [HttpPost]
        public IActionResult AddTeam([FromBody] Team team)
        {
            _teamService.AddTeam(team);
            return Ok(new { Message = "Team added!", Team = team });
        }

        // GET: api/team/best
        [HttpGet("best")]
        public IActionResult GetBestTeam()
        {
            var best = _teamService.GetBestTeam();
            return best != null ? Ok(best) : NotFound("No teams found");
        }

        // POST: api/team/match
        [HttpPost("match")]
        public IActionResult AddMatch([FromBody] Match match)
        {
            _teamService.AddMatch(match);
            return Ok(new { Message = "Match recorded!", Match = match });
        }

        // GET: api/team/{id}/form
        [HttpGet("{id}/form")]
        public IActionResult GetFormStatus(int id)
        {
            var form = _teamService.GetFormStatus(id);
            return Ok(new { TeamId = id, FormStatus = form });
        }

        // GET: api/team/stable
        [HttpGet("stable")]
        public IActionResult GetMostStableTeam()
        {
            var stable = _teamService.GetMostStableTeam();
            return stable != null ? Ok(stable) : NotFound("No data for stability analysis");
        }

        // GET: api/team/{id}/analytics
        [HttpGet("{id}/analytics")]
        public IActionResult GetAnalytics(int id)
        {
            var analytics = new AnalyticsDto
            {
                TeamId = id,
                FormComment = _teamService.GetAdvancedForm(id),
                PowerScore = _teamService.GetPowerScore(id)
            };
            return Ok(analytics);
        }

        // GET: api/team/{id}/ai-comment
        [HttpGet("{id}/ai-comment")]
        public async Task<IActionResult> GetAiComment(int id, [FromServices] AiService aiService)
        {
            var team = _teamService.GetTeams().FirstOrDefault(t => t.Id == id);
            if (team == null) return NotFound("Team not found");

            var scores = _teamService.GetLast5MatchesScores(id);
            var powerScore = _teamService.GetPowerScore(id);

            var comment = await aiService.GetTeamAnalysisAsync(team, scores, powerScore);
            return Ok(new { TeamId = id, Comment = comment });
        }
    }
}
