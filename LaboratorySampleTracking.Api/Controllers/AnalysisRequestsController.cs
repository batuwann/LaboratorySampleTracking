
using FluentValidation;
using LaboratorySampleTracking.Api.DTOs;
using LaboratorySampleTracking.Api.Services;
using Microsoft.AspNetCore.Mvc;
using LaboratorySampleTracking.Api.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace LaboratorySampleTracking.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnalysisRequestsController : ControllerBase
{
    private readonly IAnalysisRequestService _service;
    private readonly IValidator<CreateAnalysisRequestDto> _validator;
    private readonly IAnalysisUpdateService _updateService;
    private readonly IValidator<CreateAnalysisUpdateDto> _updateValidator;

    public AnalysisRequestsController(
        IAnalysisRequestService service,
        IValidator<CreateAnalysisRequestDto> validator,
        IAnalysisUpdateService updateService,
        IValidator<CreateAnalysisUpdateDto> updateValidator)
    {
        _service = service;
        _validator = validator;
        _updateService = updateService;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 50)
        {
            return BadRequest("Invalid page number or page size.");
        }

        int? userId = User.IsInRole("LabExpert")
            ? null
            : int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _service.GetAllAsync(pageNumber, pageSize, userId);

        var requestDtos = result.Items.Select(request => new AnalysisRequestDto
        {
            Id = request.Id,
            CompanyName = request.CompanyName,
            SampleName = request.SampleName,
            SampleType = request.SampleType,
            SampleDescription = request.SampleDescription,
            SamplingDate = request.SamplingDate,
            Status = request.Status,
            ResultSummary = request.ResultSummary,
            CreatedAt = request.CreatedAt
        }).ToList();

        var pagedResult = new PagedResult<AnalysisRequestDto>
        {
            Items = requestDtos,
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalPages = result.TotalPages
        };

        return Ok(pagedResult);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _service.GetByIdWithUpdatesAsync(id);

        if (request is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("LabExpert") &&
            request.UserId != int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!))
        {
            return Forbid();
        }

        var requestDto = new AnalysisRequestDto
        {
            Id = request.Id,
            CompanyName = request.CompanyName,
            SampleName = request.SampleName,
            SampleType = request.SampleType,
            SampleDescription = request.SampleDescription,
            SamplingDate = request.SamplingDate,
            Status = request.Status,
            ResultSummary = request.ResultSummary,
            CreatedAt = request.CreatedAt,
            Updates = request.Updates.Select(update => new AnalysisUpdateDto
            {
                Id = update.Id,
                StageName = update.StageName,
                MeasurementParameter = update.MeasurementParameter,
                MeasurementValue = update.MeasurementValue,
                MeasurementUnit = update.MeasurementUnit,
                Note = update.Note,
                CreatedAt = update.CreatedAt
            }).ToList()
        };

        return Ok(requestDto);
    }

    [HttpPost]
    [Authorize(Roles = "Company")]
    public async Task<IActionResult> Create(CreateAnalysisRequestDto dto)
    {
        var validationResult = await _validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var request = new AnalysisRequest
        {
            CompanyName = dto.CompanyName,
            SampleName = dto.SampleName,
            SampleType = dto.SampleType,
            SampleDescription = dto.SampleDescription,
            SamplingDate = dto.SamplingDate,
            UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        };

        var createdRequest = await _service.CreateAsync(request);

        var responseDto = new AnalysisRequestDto
        {
            Id = createdRequest.Id,
            CompanyName = createdRequest.CompanyName,
            SampleName = createdRequest.SampleName,
            SampleType = createdRequest.SampleType,
            SampleDescription = createdRequest.SampleDescription,
            SamplingDate = createdRequest.SamplingDate,
            Status = createdRequest.Status,
            ResultSummary = createdRequest.ResultSummary,
            CreatedAt = createdRequest.CreatedAt
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdRequest.Id },
            responseDto);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "LabExpert")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] string newStatus)
    {
        await _service.ChangeStatusAsync(id, newStatus);

        return Ok(new { Message = "Analysis request status updated successfully." });
    }

    [HttpPost("{id}/updates")]
    [Authorize(Roles = "LabExpert")]
    public async Task<IActionResult> CreateUpdate(
        int id,
        CreateAnalysisUpdateDto dto)
    {
        var validationResult = await _updateValidator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        int expertId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _updateService.CreateAsync(id, dto, expertId);

        return Ok(result);
    }
}
