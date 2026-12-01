using GroupOneProject.Contracts;
using GroupOneProject.Domain;
using GroupOneProject.Persistence;
using Microsoft.Data.Sqlite;

namespace GroupOneProject.Service;

/// <summary>
/// Provides SQLite-backed CRUD operations for rewards.
/// </summary>
public class RewardServiceSqlite : IRewardService
{
    public void AddReward(Reward reward)
    {
        if (reward == null)
        {
            throw new ArgumentNullException(nameof(reward));
        }

        using var connection = DbInitializer.OpenConnection();

        using (var idCheck = connection.CreateCommand())
        {
            idCheck.CommandText = "SELECT EXISTS(SELECT 1 FROM Rewards WHERE RewardID = $id);";
            idCheck.Parameters.AddWithValue("$id", reward.RewardID.ToString());
            if (Convert.ToInt64(idCheck.ExecuteScalar()) != 0)
            {
                throw new ArgumentException("A reward with this ID already exists.");
            }
        }

        using var insert = connection.CreateCommand();
        insert.CommandText = @"
            INSERT INTO Rewards (RewardID, RewardName, Cost, Quantity)
            VALUES ($id, $name, $cost, $quantity);";
        insert.Parameters.AddWithValue("$id", reward.RewardID.ToString());
        insert.Parameters.AddWithValue("$name", reward.RewardName);
        insert.Parameters.AddWithValue("$cost", reward.Cost);
        insert.Parameters.AddWithValue("$quantity", reward.Quantity);
        insert.ExecuteNonQuery();
    }

    public void RemoveReward(Guid rewardId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Rewards WHERE RewardID = $id;";
        command.Parameters.AddWithValue("$id", rewardId.ToString());

        if (command.ExecuteNonQuery() == 0)
        {
            throw new KeyNotFoundException("Reward was not found.");
        }
    }

    public void IncreaseRewardQuantity(Guid rewardId, int amount)
    {
        FindReward(rewardId);
        if (amount <= 0)
        {
            throw new ArgumentException("amount must be positive");
        }

        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Rewards
            SET Quantity = Quantity + $amount
            WHERE RewardID = $id;";
        command.Parameters.AddWithValue("$amount", amount);
        command.Parameters.AddWithValue("$id", rewardId.ToString());
        command.ExecuteNonQuery();
    }

    public void DecreaseRewardQuantity(Guid rewardId, int amount)
    {
        FindReward(rewardId);
        if (amount <= 0)
        {
            throw new ArgumentException("amount must be positive");
        }

        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            UPDATE Rewards
            SET Quantity = Quantity - $amount
            WHERE RewardID = $id;";
        command.Parameters.AddWithValue("$amount", amount);
        command.Parameters.AddWithValue("$id", rewardId.ToString());
        command.ExecuteNonQuery();
    }

    public Reward FindReward(Guid rewardId)
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT RewardID, RewardName, Cost, Quantity
            FROM Rewards
            WHERE RewardID = $id;";
        command.Parameters.AddWithValue("$id", rewardId.ToString());

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new KeyNotFoundException("Reward was not found.");
        }

        return MapReward(reader);
    }

    public IReadOnlyList<Reward> GetAllRewards()
    {
        using var connection = DbInitializer.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT RewardID, RewardName, Cost, Quantity
            FROM Rewards
            ORDER BY RewardName, RewardID;";

        using var reader = command.ExecuteReader();
        var rewards = new List<Reward>();
        while (reader.Read())
        {
            rewards.Add(MapReward(reader));
        }

        return rewards.AsReadOnly();
    }

    private static Reward MapReward(SqliteDataReader reader)
    {
        Guid rewardId = Guid.Parse(reader.GetString(0));
        string rewardName = reader.GetString(1);
        int cost = reader.GetInt32(2);
        int quantity = reader.GetInt32(3);

        // We could instead remove the reward from the db if quantity would be <= 0 after update
        if (quantity <= 0)
        {
            var reward = new Reward(rewardId, rewardName, cost, 1);
            reward.Quantity = quantity;
            return reward;
        }

        return new Reward(rewardId, rewardName, cost, quantity);
    }
}
