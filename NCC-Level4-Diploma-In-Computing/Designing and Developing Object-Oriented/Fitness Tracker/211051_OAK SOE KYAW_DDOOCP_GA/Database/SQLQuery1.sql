SELECT TOP (1000) [TrackID]
      ,[AppUserID]
      ,[FitnessActivityID]
      ,[UserActivityName]
      ,[Goal]
      ,[TotalCalorieBurn]
      ,[TrackStatus]
      ,[TrackDate]
  FROM [FitnessDB].[dbo].[TrackTB]

  SELECT * FROM TrackTB