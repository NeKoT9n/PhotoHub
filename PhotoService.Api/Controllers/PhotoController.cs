using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PhotoService.Api.Dto.Responses;
using PhotoService.Api.Extensions;
using PhotoService.Application.Abstractions;
using PhotoService.Application.Photos.Requests;


namespace PhotoService.Api.Controllers;

[ApiController]
[Route("/photos")]
public class PhotoController(IPhotoService photoService, IValidator<CreatePhotoRequest> photoValidator) : Controller
{
    [HttpGet]
    public async Task<ActionResult<List<PhotoResponse>>> GetPhotosAsync()
    {
        var photos = await photoService.GetAll();
        
        var response = photos.Select(p => new PhotoResponse(p.ProfileId.Value, p.PhotoPath.Value));
        
        return Ok(response);
    }

    [HttpPost("new")]
    public async Task<ActionResult> AddPhotoAsync([FromBody] CreatePhotoRequest request)
    {
        var validationResult = await photoValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return validationResult.ToValidationErrorResponse();
        
        await photoService.Create(request);
        return Ok();
    }
    
    [HttpGet("{profileId:guid}")]
    public async Task<ActionResult<IEnumerable<PhotoResponse>>> GetPhotosByProfileIdAsync(Guid profileId)
    {
        var photos = await photoService.GetByProfileId(profileId);

        var response = photos.Select(p => new PhotoResponse(p.ProfileId.Value, p.PhotoPath.Value));
        
        return Ok(response);
    }
}