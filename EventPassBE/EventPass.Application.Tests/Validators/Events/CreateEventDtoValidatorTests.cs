using System;
using System.Linq;
using EventPass.Application.DTOs.EventDTOs;
using EventPass.Application.Validators.Events;
using Xunit;

namespace EventPass.Application.Tests.Validators.Events
{
    public class CreateEventDtoValidatorTests
    {
        [Fact]
        public void CreateEventDtoValidator_StartDateInPast_ShouldBeValid_WhenEndDateIsNotBeforeStartDate()
        {
            
            var validator = new CreateEventDtoValidator();

            var dto = new CreateEventDto
            {
                Name = "Test event",
                Description = "Some description",
                BannerURL = "https://example.com/banner.jpg",
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(-1),
                Duration = new TimeOnly(1, 0),
                MinimumAge = 0,
                PerformerID = 1,
                CategoryId = 1,
                OrganizerID = 1,
                VenueId = 1
            };

            
            var result = validator.Validate(dto);

            
            Assert.True(result.IsValid);
        }

        [Fact]
        public void CreateEventDtoValidator_EndDateBeforeStartDate_ShouldBeInvalid()
        {
            
            var validator = new CreateEventDtoValidator();
            var start = DateTime.UtcNow.AddDays(5); 

            var dto = new CreateEventDto
            {
                Name = "Test event",
                Description = "Some description",
                BannerURL = "https://example.com/banner.jpg",
                StartDate = start,
                EndDate = start.AddDays(-1), 
                Duration = new TimeOnly(1, 0),
                MinimumAge = 0,
                PerformerID = 1,
                CategoryId = 1,
                OrganizerID = 1,
                VenueId = 1
            };

            
            var result = validator.Validate(dto);

           
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "EndDate");
        }

        [Fact]
        public void CreateEventDtoValidator_EndDateSameDayAsStartDate_ShouldBeValid()
        {
            var validator = new CreateEventDtoValidator();
            var start = DateTime.UtcNow.AddDays(3).Date.AddHours(18);

            var dto = new CreateEventDto
            {
                Name = "Test event",
                Description = "Some description",
                BannerURL = "https://example.com/banner.jpg",
                StartDate = start,
                EndDate = start.Date.AddHours(9),
                Duration = new TimeOnly(1, 0),
                MinimumAge = 0,
                PerformerID = 1,
                CategoryId = 1,
                OrganizerID = 1,
                VenueId = 1
            };

            var result = validator.Validate(dto);

            Assert.True(result.IsValid);
        }

        [Fact]
        public void CreateEventDtoValidator_EndDateEqualToStartDate_ShouldBeValid()
        {
            var validator = new CreateEventDtoValidator();
            var sameMoment = DateTime.UtcNow.AddDays(2).Date.AddHours(22);

            var dto = new CreateEventDto
            {
                Name = "Test event",
                Description = "Some description",
                BannerURL = "https://example.com/banner.jpg",
                StartDate = sameMoment,
                EndDate = sameMoment,
                Duration = new TimeOnly(1, 0),
                MinimumAge = 0,
                PerformerID = 1,
                CategoryId = 1,
                OrganizerID = 1,
                VenueId = 1
            };

            var result = validator.Validate(dto);

            Assert.True(result.IsValid);
        }
    }
}
