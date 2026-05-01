using CRM.Application.DTOs;
using CRM.Application.Services;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Domain.Interfaces.Repositories;
using CRM.Domain.ValueObjects;
using Moq;

namespace CRM.Application.Tests.Services;

public class LeadServiceTests
{
    private readonly Mock<ILeadRepository> _leadRepo = new();
    private readonly Mock<ICustomerRepository> _customerRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly LeadService _service;

    public LeadServiceTests()
    {
        _service = new LeadService(_leadRepo.Object, _customerRepo.Object, _userRepo.Object);
    }

    private static Lead MakeLead(LeadStatus status = LeadStatus.New) => new()
    {
        Id = Guid.NewGuid(),
        FirstName = "Jane",
        LastName = "Doe",
        Email = Email.Create("jane@example.com"),
        Status = status,
        Source = LeadSource.Website,
        CreatedAt = DateTime.UtcNow
    };

    // --- GetByIdAsync ---

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsDto()
    {
        var lead = MakeLead();
        _leadRepo.Setup(r => r.GetByIdAsync(lead.Id)).ReturnsAsync(lead);

        var result = await _service.GetByIdAsync(lead.Id);

        Assert.Equal(lead.Id, result.Id);
        Assert.Equal("jane@example.com", result.Email);
        Assert.Equal("Jane", result.FirstName);
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ThrowsKeyNotFoundException()
    {
        _leadRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Lead?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid()));
    }

    // --- GetAllAsync ---

    [Fact]
    public async Task GetAllAsync_ReturnsAllLeads()
    {
        var leads = new[] { MakeLead(), MakeLead() };
        _leadRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(leads);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllAsync_EmptyList_ReturnsEmpty()
    {
        _leadRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Lead>());

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
    }

    // --- CreateAsync ---

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedLead()
    {
        var request = new CreateLeadRequest(
            "John", "Smith", "john@example.com", null,
            "Acme Corp", "CEO", LeadSource.Referral, null, null);

        _leadRepo.Setup(r => r.AddAsync(It.IsAny<Lead>()))
            .Callback<Lead>(l => l.Id = Guid.NewGuid())
            .ReturnsAsync((Lead l) => l);

        var result = await _service.CreateAsync(request);

        Assert.Equal("John", result.FirstName);
        Assert.Equal("john@example.com", result.Email);
        Assert.Equal(LeadStatus.New, result.Status);
        Assert.Equal(0, result.Score);
        _leadRepo.Verify(r => r.AddAsync(It.IsAny<Lead>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_SetsStatusToNewAndScoreToZero()
    {
        Lead? captured = null;
        _leadRepo.Setup(r => r.AddAsync(It.IsAny<Lead>()))
            .Callback<Lead>(l => { captured = l; l.Id = Guid.NewGuid(); })
            .ReturnsAsync((Lead l) => l);

        await _service.CreateAsync(new CreateLeadRequest(
            "A", "B", "a@b.com", null, null, null, LeadSource.Other, null, null));

        Assert.NotNull(captured);
        Assert.Equal(LeadStatus.New, captured!.Status);
        Assert.Equal(0, captured.Score);
    }

    // --- UpdateAsync ---

    [Fact]
    public async Task UpdateAsync_ExistingLead_ReturnsUpdatedDto()
    {
        var lead = MakeLead();
        _leadRepo.Setup(r => r.GetByIdAsync(lead.Id)).ReturnsAsync(lead);
        _leadRepo.Setup(r => r.UpdateAsync(It.IsAny<Lead>())).Returns(Task.CompletedTask);

        var request = new UpdateLeadRequest(
            "Updated", "Name", "updated@example.com", "+15551234567",
            "New Corp", "CTO", LeadStatus.Qualified, 80, "Some notes", null);

        var result = await _service.UpdateAsync(lead.Id, request);

        Assert.Equal("Updated", result.FirstName);
        Assert.Equal("updated@example.com", result.Email);
        Assert.Equal(LeadStatus.Qualified, result.Status);
        Assert.Equal(80, result.Score);
    }

    [Fact]
    public async Task UpdateAsync_NotFound_ThrowsKeyNotFoundException()
    {
        _leadRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Lead?)null);

        var request = new UpdateLeadRequest(
            "A", "B", "a@b.com", null, null, null, LeadStatus.New, 0, null, null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.UpdateAsync(Guid.NewGuid(), request));
    }

    // --- DeleteAsync ---

    [Fact]
    public async Task DeleteAsync_CallsRepository()
    {
        var id = Guid.NewGuid();
        _leadRepo.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);

        await _service.DeleteAsync(id);

        _leadRepo.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    // --- ConvertToCustomerAsync ---

    [Fact]
    public async Task ConvertToCustomerAsync_ValidLead_CreatesCustomerAndUpdatesLead()
    {
        var lead = MakeLead(LeadStatus.Qualified);
        _leadRepo.Setup(r => r.GetByIdAsync(lead.Id)).ReturnsAsync(lead);
        _customerRepo.Setup(r => r.AddAsync(It.IsAny<Customer>()))
            .Callback<Customer>(c => c.Id = Guid.NewGuid())
            .ReturnsAsync((Customer c) => c);
        _leadRepo.Setup(r => r.UpdateAsync(It.IsAny<Lead>())).Returns(Task.CompletedTask);

        var result = await _service.ConvertToCustomerAsync(lead.Id);

        Assert.Equal(LeadStatus.Converted, result.Status);
        _customerRepo.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
        _leadRepo.Verify(r => r.UpdateAsync(It.IsAny<Lead>()), Times.Once);
    }

    [Fact]
    public async Task ConvertToCustomerAsync_AlreadyConverted_ThrowsInvalidOperationException()
    {
        var lead = MakeLead(LeadStatus.Converted);
        _leadRepo.Setup(r => r.GetByIdAsync(lead.Id)).ReturnsAsync(lead);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ConvertToCustomerAsync(lead.Id));
    }

    [Fact]
    public async Task ConvertToCustomerAsync_NotFound_ThrowsKeyNotFoundException()
    {
        _leadRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Lead?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.ConvertToCustomerAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ConvertToCustomerAsync_SetsConvertedDateToUtcNow()
    {
        var lead = MakeLead(LeadStatus.New);
        Lead? updatedLead = null;
        _leadRepo.Setup(r => r.GetByIdAsync(lead.Id)).ReturnsAsync(lead);
        _customerRepo.Setup(r => r.AddAsync(It.IsAny<Customer>()))
            .Callback<Customer>(c => c.Id = Guid.NewGuid())
            .ReturnsAsync((Customer c) => c);
        _leadRepo.Setup(r => r.UpdateAsync(It.IsAny<Lead>()))
            .Callback<Lead>(l => updatedLead = l)
            .Returns(Task.CompletedTask);

        await _service.ConvertToCustomerAsync(lead.Id);

        Assert.NotNull(updatedLead?.ConvertedDate);
        Assert.True(updatedLead!.ConvertedDate > DateTime.UtcNow.AddSeconds(-5));
    }
}
