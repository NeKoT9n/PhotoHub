using Microsoft.AspNetCore.Mvc;
using PhotoHub.Domain.Models;
using PhotoService.Api.Dto.Requests;
using PhotoService.Infostructure.DataAccess.Repositories;

namespace PhotoService.Api.Controllers;

[ApiController]
[Route("/photos")]
public class PhotoController(PhotoRepository photoRepository) : Controller
{
    [HttpGet]
    public async Task<ActionResult<List<Photo>>> GetPhotosAsync()
    {
        var photos = await photoRepository.GetAll();
        
        return Ok(photos);
    }

    [HttpPost("new")]
    public async Task<ActionResult> AddPhotoAsync([FromBody] AddPhotoRequest request)
    {
        return Ok();
    }
    
    [HttpGet("{profileId:guid}")]
    public async Task<ActionResult> GetPhotosByProfileIdAsync(Guid profileId)
    {
        return Ok();
    }
}