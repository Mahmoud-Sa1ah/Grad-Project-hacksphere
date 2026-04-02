using PentestHub.API.Data.DTOs;
using PentestHub.API.Repositories;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDTO?> GetUserByIdAsync(int userId)
    {
        var user = await _userRepository.GetUserWithFollowsAndBadgesAsync(userId);
        if (user == null) return null;

        return new UserDTO
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role?.RoleName ?? "Learner",
            ProfilePhoto = user.ProfilePhoto,
            Bio = user.Bio,
            Points = user.Points,
            CompletedRooms = user.CompletedRooms,
            Streak = user.Streak,
            GithubUrl = user.GithubUrl,
            TwitterUrl = user.TwitterUrl,
            LinkedinUrl = user.LinkedinUrl,
            WebsiteUrl = user.WebsiteUrl,
            FollowerCount = user.Followers?.Count ?? 0,
            FollowingCount = user.Following?.Count ?? 0
        };
    }

    public async Task<bool> UpdateProfilePhotoAsync(int userId, string photoUrl)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        user.ProfilePhoto = photoUrl;
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProfilePhotoAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        user.ProfilePhoto = null;
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateBioAsync(int userId, string bio)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        user.Bio = bio;
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateNameAsync(int userId, string name)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        user.Name = name;
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAccountAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        await _userRepository.DeleteAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateSocialsAsync(int userId, string? github, string? twitter, string? linkedin, string? website)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return false;

        user.GithubUrl = github;
        user.TwitterUrl = twitter;
        user.LinkedinUrl = linkedin;
        user.WebsiteUrl = website;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> FollowUserAsync(int followerId, int followedId)
    {
        if (followerId == followedId) return false;

        var isAlreadyFollowing = await _userRepository.IsFollowerAsync(followerId, followedId);
        if (isAlreadyFollowing) return true;

        var follow = new UserFollow
        {
            FollowerId = followerId,
            FollowedId = followedId
        };

        await _userRepository.AddFollowAsync(follow);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnfollowUserAsync(int followerId, int followedId)
    {
        await _userRepository.RemoveFollowAsync(followerId, followedId);
        await _userRepository.SaveChangesAsync();
        return true;
    }

    public async Task<MiniProfileDTO?> GetMiniProfileAsync(int userId, int? currentUserId)
    {
        var user = await _userRepository.GetUserWithFollowsAndBadgesAsync(userId);
        if (user == null) return null;

        bool isFollowing = false;
        if (currentUserId.HasValue)
        {
            isFollowing = await _userRepository.IsFollowerAsync(currentUserId.Value, userId);
        }

        int rank = await _userRepository.GetRankAsync(user.Points);

        return new MiniProfileDTO
        {
            UserId = user.UserId,
            Name = user.Name,
            Bio = user.Bio,
            ProfilePhoto = user.ProfilePhoto,
            Role = user.Role?.RoleName ?? "Learner",
            Points = user.Points,
            CompletedRooms = user.CompletedRooms,
            Streak = user.Streak,
            Rank = rank,
            FollowerCount = user.Followers?.Count ?? 0,
            FollowingCount = user.Following?.Count ?? 0,
            IsFollowing = isFollowing,
            GithubUrl = user.GithubUrl,
            TwitterUrl = user.TwitterUrl,
            LinkedinUrl = user.LinkedinUrl,
            WebsiteUrl = user.WebsiteUrl,
            Badges = user.UserBadges?.Select(ub => new BadgeDTO
            {
                BadgeId = ub.BadgeId,
                Name = ub.Badge?.Name ?? string.Empty,
                IconUrl = ub.Badge?.IconUrl
            }).ToList() ?? new List<BadgeDTO>()
        };
    }

    public async Task<MiniProfileDTO?> GetPublicProfileByUsernameAsync(string username, int? currentUserId)
    {
        var user = await _userRepository.GetByUsernameAsync(username);
        if (user == null) return null;

        // Use the existing GetMiniProfileAsync logic but with the user object we just found
        return await GetMiniProfileAsync(user.UserId, currentUserId);
    }
}
