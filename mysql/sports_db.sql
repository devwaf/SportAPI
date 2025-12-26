/*
 Navicat Premium Data Transfer

 Source Server         : mysql
 Source Server Type    : MySQL
 Source Server Version : 50731
 Source Host           : localhost:3306
 Source Schema         : sports_db

 Target Server Type    : MySQL
 Target Server Version : 50731
 File Encoding         : 65001

 Date: 26/12/2025 10:18:17
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for __efmigrationshistory
-- ----------------------------
DROP TABLE IF EXISTS `__efmigrationshistory`;
CREATE TABLE `__efmigrationshistory`  (
  `MigrationId` varchar(150) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `ProductVersion` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`MigrationId`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpauditlogs
-- ----------------------------
DROP TABLE IF EXISTS `abpauditlogs`;
CREATE TABLE `abpauditlogs`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NULL DEFAULT NULL,
  `ServiceName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `MethodName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Parameters` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ReturnValue` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `ExecutionTime` datetime(6) NOT NULL,
  `ExecutionDuration` int(11) NOT NULL,
  `ClientIpAddress` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClientName` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `BrowserInfo` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ExceptionMessage` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Exception` varchar(2000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ImpersonatorUserId` bigint(20) NULL DEFAULT NULL,
  `ImpersonatorTenantId` int(11) NULL DEFAULT NULL,
  `CustomData` varchar(2000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpAuditLogs_TenantId_ExecutionDuration`(`TenantId`, `ExecutionDuration`) USING BTREE,
  INDEX `IX_AbpAuditLogs_TenantId_ExecutionTime`(`TenantId`, `ExecutionTime`) USING BTREE,
  INDEX `IX_AbpAuditLogs_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 36686 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpbackgroundjobs
-- ----------------------------
DROP TABLE IF EXISTS `abpbackgroundjobs`;
CREATE TABLE `abpbackgroundjobs`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `JobType` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `JobArgs` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `TryCount` smallint(6) NOT NULL,
  `NextTryTime` datetime(6) NOT NULL,
  `LastTryTime` datetime(6) NULL DEFAULT NULL,
  `IsAbandoned` tinyint(1) NOT NULL,
  `Priority` tinyint(3) UNSIGNED NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpBackgroundJobs_IsAbandoned_NextTryTime`(`IsAbandoned`, `NextTryTime`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpdynamicentityproperties
-- ----------------------------
DROP TABLE IF EXISTS `abpdynamicentityproperties`;
CREATE TABLE `abpdynamicentityproperties`  (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `EntityFullName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `DynamicPropertyId` int(11) NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  UNIQUE INDEX `IX_AbpDynamicEntityProperties_EntityFullName_DynamicPropertyId_~`(`EntityFullName`, `DynamicPropertyId`, `TenantId`) USING BTREE,
  INDEX `IX_AbpDynamicEntityProperties_DynamicPropertyId`(`DynamicPropertyId`) USING BTREE,
  CONSTRAINT `FK_AbpDynamicEntityProperties_AbpDynamicProperties_DynamicPrope~` FOREIGN KEY (`DynamicPropertyId`) REFERENCES `abpdynamicproperties` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpdynamicentitypropertyvalues
-- ----------------------------
DROP TABLE IF EXISTS `abpdynamicentitypropertyvalues`;
CREATE TABLE `abpdynamicentitypropertyvalues`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `Value` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `EntityId` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `DynamicEntityPropertyId` int(11) NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpDynamicEntityPropertyValues_DynamicEntityPropertyId`(`DynamicEntityPropertyId`) USING BTREE,
  CONSTRAINT `FK_AbpDynamicEntityPropertyValues_AbpDynamicEntityProperties_Dy~` FOREIGN KEY (`DynamicEntityPropertyId`) REFERENCES `abpdynamicentityproperties` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpdynamicproperties
-- ----------------------------
DROP TABLE IF EXISTS `abpdynamicproperties`;
CREATE TABLE `abpdynamicproperties`  (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `PropertyName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `DisplayName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `InputType` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Permission` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  UNIQUE INDEX `IX_AbpDynamicProperties_PropertyName_TenantId`(`PropertyName`, `TenantId`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpdynamicpropertyvalues
-- ----------------------------
DROP TABLE IF EXISTS `abpdynamicpropertyvalues`;
CREATE TABLE `abpdynamicpropertyvalues`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `Value` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `DynamicPropertyId` int(11) NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpDynamicPropertyValues_DynamicPropertyId`(`DynamicPropertyId`) USING BTREE,
  CONSTRAINT `FK_AbpDynamicPropertyValues_AbpDynamicProperties_DynamicPropert~` FOREIGN KEY (`DynamicPropertyId`) REFERENCES `abpdynamicproperties` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpeditions
-- ----------------------------
DROP TABLE IF EXISTS `abpeditions`;
CREATE TABLE `abpeditions`  (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `DisplayName` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpentitychanges
-- ----------------------------
DROP TABLE IF EXISTS `abpentitychanges`;
CREATE TABLE `abpentitychanges`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `ChangeTime` datetime(6) NOT NULL,
  `ChangeType` tinyint(3) UNSIGNED NOT NULL,
  `EntityChangeSetId` bigint(20) NOT NULL,
  `EntityId` varchar(48) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeFullName` varchar(192) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpEntityChanges_EntityChangeSetId`(`EntityChangeSetId`) USING BTREE,
  INDEX `IX_AbpEntityChanges_EntityTypeFullName_EntityId`(`EntityTypeFullName`, `EntityId`) USING BTREE,
  CONSTRAINT `FK_AbpEntityChanges_AbpEntityChangeSets_EntityChangeSetId` FOREIGN KEY (`EntityChangeSetId`) REFERENCES `abpentitychangesets` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpentitychangesets
-- ----------------------------
DROP TABLE IF EXISTS `abpentitychangesets`;
CREATE TABLE `abpentitychangesets`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `BrowserInfo` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClientIpAddress` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClientName` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `ExtensionData` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `ImpersonatorTenantId` int(11) NULL DEFAULT NULL,
  `ImpersonatorUserId` bigint(20) NULL DEFAULT NULL,
  `Reason` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpEntityChangeSets_TenantId_CreationTime`(`TenantId`, `CreationTime`) USING BTREE,
  INDEX `IX_AbpEntityChangeSets_TenantId_Reason`(`TenantId`, `Reason`) USING BTREE,
  INDEX `IX_AbpEntityChangeSets_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpentitypropertychanges
-- ----------------------------
DROP TABLE IF EXISTS `abpentitypropertychanges`;
CREATE TABLE `abpentitypropertychanges`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `EntityChangeId` bigint(20) NOT NULL,
  `NewValue` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `OriginalValue` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `PropertyName` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `PropertyTypeFullName` varchar(192) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `NewValueHash` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `OriginalValueHash` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpEntityPropertyChanges_EntityChangeId`(`EntityChangeId`) USING BTREE,
  CONSTRAINT `FK_AbpEntityPropertyChanges_AbpEntityChanges_EntityChangeId` FOREIGN KEY (`EntityChangeId`) REFERENCES `abpentitychanges` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpfeatures
-- ----------------------------
DROP TABLE IF EXISTS `abpfeatures`;
CREATE TABLE `abpfeatures`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `Name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Value` varchar(2000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Discriminator` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `EditionId` int(11) NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpFeatures_EditionId_Name`(`EditionId`, `Name`) USING BTREE,
  INDEX `IX_AbpFeatures_TenantId_Name`(`TenantId`, `Name`) USING BTREE,
  CONSTRAINT `FK_AbpFeatures_AbpEditions_EditionId` FOREIGN KEY (`EditionId`) REFERENCES `abpeditions` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abplanguages
-- ----------------------------
DROP TABLE IF EXISTS `abplanguages`;
CREATE TABLE `abplanguages`  (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `Name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `DisplayName` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Icon` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `IsDisabled` tinyint(1) NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpLanguages_TenantId_Name`(`TenantId`, `Name`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 14 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abplanguagetexts
-- ----------------------------
DROP TABLE IF EXISTS `abplanguagetexts`;
CREATE TABLE `abplanguagetexts`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `LanguageName` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Source` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Key` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Value` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpLanguageTexts_TenantId_Source_LanguageName_Key`(`TenantId`, `Source`, `LanguageName`, `Key`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpnotifications
-- ----------------------------
DROP TABLE IF EXISTS `abpnotifications`;
CREATE TABLE `abpnotifications`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `NotificationName` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Data` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `DataTypeName` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeName` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeAssemblyQualifiedName` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityId` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Severity` tinyint(3) UNSIGNED NOT NULL,
  `UserIds` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `ExcludedUserIds` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `TenantIds` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpnotificationsubscriptions
-- ----------------------------
DROP TABLE IF EXISTS `abpnotificationsubscriptions`;
CREATE TABLE `abpnotificationsubscriptions`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `NotificationName` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeName` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeAssemblyQualifiedName` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityId` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpNotificationSubscriptions_NotificationName_EntityTypeName~`(`NotificationName`, `EntityTypeName`, `EntityId`, `UserId`) USING BTREE,
  INDEX `IX_AbpNotificationSubscriptions_TenantId_NotificationName_Entit~`(`TenantId`, `NotificationName`, `EntityTypeName`, `EntityId`, `UserId`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abporganizationunitroles
-- ----------------------------
DROP TABLE IF EXISTS `abporganizationunitroles`;
CREATE TABLE `abporganizationunitroles`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `RoleId` int(11) NOT NULL,
  `OrganizationUnitId` bigint(20) NOT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpOrganizationUnitRoles_TenantId_OrganizationUnitId`(`TenantId`, `OrganizationUnitId`) USING BTREE,
  INDEX `IX_AbpOrganizationUnitRoles_TenantId_RoleId`(`TenantId`, `RoleId`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abporganizationunits
-- ----------------------------
DROP TABLE IF EXISTS `abporganizationunits`;
CREATE TABLE `abporganizationunits`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `ParentId` bigint(20) NULL DEFAULT NULL,
  `Code` varchar(95) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `DisplayName` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpOrganizationUnits_ParentId`(`ParentId`) USING BTREE,
  INDEX `IX_AbpOrganizationUnits_TenantId_Code`(`TenantId`, `Code`) USING BTREE,
  CONSTRAINT `FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId` FOREIGN KEY (`ParentId`) REFERENCES `abporganizationunits` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abppermissions
-- ----------------------------
DROP TABLE IF EXISTS `abppermissions`;
CREATE TABLE `abppermissions`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `Name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `IsGranted` tinyint(1) NOT NULL,
  `Discriminator` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `RoleId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpPermissions_RoleId`(`RoleId`) USING BTREE,
  INDEX `IX_AbpPermissions_TenantId_Name`(`TenantId`, `Name`) USING BTREE,
  INDEX `IX_AbpPermissions_UserId`(`UserId`) USING BTREE,
  CONSTRAINT `FK_AbpPermissions_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `abproles` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpPermissions_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `abpusers` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 8 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abproleclaims
-- ----------------------------
DROP TABLE IF EXISTS `abproleclaims`;
CREATE TABLE `abproleclaims`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `RoleId` int(11) NOT NULL,
  `ClaimType` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClaimValue` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpRoleClaims_RoleId`(`RoleId`) USING BTREE,
  INDEX `IX_AbpRoleClaims_TenantId_ClaimType`(`TenantId`, `ClaimType`) USING BTREE,
  CONSTRAINT `FK_AbpRoleClaims_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `abproles` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abproles
-- ----------------------------
DROP TABLE IF EXISTS `abproles`;
CREATE TABLE `abproles`  (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Description` varchar(5000) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `Name` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `DisplayName` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `IsStatic` tinyint(1) NOT NULL,
  `IsDefault` tinyint(1) NOT NULL,
  `NormalizedName` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `ConcurrencyStamp` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpRoles_CreatorUserId`(`CreatorUserId`) USING BTREE,
  INDEX `IX_AbpRoles_DeleterUserId`(`DeleterUserId`) USING BTREE,
  INDEX `IX_AbpRoles_LastModifierUserId`(`LastModifierUserId`) USING BTREE,
  INDEX `IX_AbpRoles_TenantId_NormalizedName`(`TenantId`, `NormalizedName`) USING BTREE,
  CONSTRAINT `FK_AbpRoles_AbpUsers_CreatorUserId` FOREIGN KEY (`CreatorUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpRoles_AbpUsers_DeleterUserId` FOREIGN KEY (`DeleterUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpRoles_AbpUsers_LastModifierUserId` FOREIGN KEY (`LastModifierUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 3 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpsettings
-- ----------------------------
DROP TABLE IF EXISTS `abpsettings`;
CREATE TABLE `abpsettings`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NULL DEFAULT NULL,
  `Name` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Value` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  UNIQUE INDEX `IX_AbpSettings_TenantId_Name_UserId`(`TenantId`, `Name`, `UserId`) USING BTREE,
  INDEX `IX_AbpSettings_UserId`(`UserId`) USING BTREE,
  CONSTRAINT `FK_AbpSettings_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 5 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abptenantnotifications
-- ----------------------------
DROP TABLE IF EXISTS `abptenantnotifications`;
CREATE TABLE `abptenantnotifications`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `NotificationName` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Data` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `DataTypeName` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeName` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityTypeAssemblyQualifiedName` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EntityId` varchar(96) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Severity` tinyint(3) UNSIGNED NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpTenantNotifications_TenantId`(`TenantId`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abptenants
-- ----------------------------
DROP TABLE IF EXISTS `abptenants`;
CREATE TABLE `abptenants`  (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  `TenancyName` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `ConnectionString` varchar(1024) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `EditionId` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpTenants_CreatorUserId`(`CreatorUserId`) USING BTREE,
  INDEX `IX_AbpTenants_DeleterUserId`(`DeleterUserId`) USING BTREE,
  INDEX `IX_AbpTenants_EditionId`(`EditionId`) USING BTREE,
  INDEX `IX_AbpTenants_LastModifierUserId`(`LastModifierUserId`) USING BTREE,
  INDEX `IX_AbpTenants_TenancyName`(`TenancyName`) USING BTREE,
  CONSTRAINT `FK_AbpTenants_AbpEditions_EditionId` FOREIGN KEY (`EditionId`) REFERENCES `abpeditions` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpTenants_AbpUsers_CreatorUserId` FOREIGN KEY (`CreatorUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpTenants_AbpUsers_DeleterUserId` FOREIGN KEY (`DeleterUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpTenants_AbpUsers_LastModifierUserId` FOREIGN KEY (`LastModifierUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 2 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpuseraccounts
-- ----------------------------
DROP TABLE IF EXISTS `abpuseraccounts`;
CREATE TABLE `abpuseraccounts`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `UserLinkId` bigint(20) NULL DEFAULT NULL,
  `UserName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `EmailAddress` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserAccounts_EmailAddress`(`EmailAddress`) USING BTREE,
  INDEX `IX_AbpUserAccounts_TenantId_EmailAddress`(`TenantId`, `EmailAddress`) USING BTREE,
  INDEX `IX_AbpUserAccounts_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE,
  INDEX `IX_AbpUserAccounts_TenantId_UserName`(`TenantId`, `UserName`) USING BTREE,
  INDEX `IX_AbpUserAccounts_UserName`(`UserName`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 27 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpuserclaims
-- ----------------------------
DROP TABLE IF EXISTS `abpuserclaims`;
CREATE TABLE `abpuserclaims`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `ClaimType` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClaimValue` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserClaims_TenantId_ClaimType`(`TenantId`, `ClaimType`) USING BTREE,
  INDEX `IX_AbpUserClaims_UserId`(`UserId`) USING BTREE,
  CONSTRAINT `FK_AbpUserClaims_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `abpusers` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpuserloginattempts
-- ----------------------------
DROP TABLE IF EXISTS `abpuserloginattempts`;
CREATE TABLE `abpuserloginattempts`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `TenancyName` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `UserId` bigint(20) NULL DEFAULT NULL,
  `UserNameOrEmailAddress` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClientIpAddress` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ClientName` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `BrowserInfo` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Result` tinyint(3) UNSIGNED NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserLoginAttempts_TenancyName_UserNameOrEmailAddress_Resu~`(`TenancyName`, `UserNameOrEmailAddress`, `Result`) USING BTREE,
  INDEX `IX_AbpUserLoginAttempts_UserId_TenantId`(`UserId`, `TenantId`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 605 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpuserlogins
-- ----------------------------
DROP TABLE IF EXISTS `abpuserlogins`;
CREATE TABLE `abpuserlogins`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `LoginProvider` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `ProviderKey` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserLogins_TenantId_LoginProvider_ProviderKey`(`TenantId`, `LoginProvider`, `ProviderKey`) USING BTREE,
  INDEX `IX_AbpUserLogins_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE,
  INDEX `IX_AbpUserLogins_UserId`(`UserId`) USING BTREE,
  CONSTRAINT `FK_AbpUserLogins_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `abpusers` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpusernotifications
-- ----------------------------
DROP TABLE IF EXISTS `abpusernotifications`;
CREATE TABLE `abpusernotifications`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `TenantNotificationId` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `State` int(11) NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserNotifications_UserId_State_CreationTime`(`UserId`, `State`, `CreationTime`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpuserorganizationunits
-- ----------------------------
DROP TABLE IF EXISTS `abpuserorganizationunits`;
CREATE TABLE `abpuserorganizationunits`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `OrganizationUnitId` bigint(20) NOT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserOrganizationUnits_TenantId_OrganizationUnitId`(`TenantId`, `OrganizationUnitId`) USING BTREE,
  INDEX `IX_AbpUserOrganizationUnits_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpuserroles
-- ----------------------------
DROP TABLE IF EXISTS `abpuserroles`;
CREATE TABLE `abpuserroles`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `RoleId` int(11) NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserRoles_TenantId_RoleId`(`TenantId`, `RoleId`) USING BTREE,
  INDEX `IX_AbpUserRoles_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE,
  INDEX `IX_AbpUserRoles_UserId`(`UserId`) USING BTREE,
  CONSTRAINT `FK_AbpUserRoles_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `abpusers` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 19 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpusers
-- ----------------------------
DROP TABLE IF EXISTS `abpusers`;
CREATE TABLE `abpusers`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  `AuthenticationSource` varchar(64) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `UserName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `EmailAddress` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Password` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `EmailConfirmationCode` varchar(328) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `PasswordResetCode` varchar(328) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `LockoutEndDateUtc` datetime(6) NULL DEFAULT NULL,
  `AccessFailedCount` int(11) NOT NULL,
  `IsLockoutEnabled` tinyint(1) NOT NULL,
  `PhoneNumber` varchar(32) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `IsPhoneNumberConfirmed` tinyint(1) NOT NULL,
  `SecurityStamp` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `IsTwoFactorEnabled` tinyint(1) NOT NULL,
  `IsEmailConfirmed` tinyint(1) NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `NormalizedUserName` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `NormalizedEmailAddress` varchar(256) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `ConcurrencyStamp` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Gender` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `HeadPortrait` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Height` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `SelfIntroduction` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Weight` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUsers_CreatorUserId`(`CreatorUserId`) USING BTREE,
  INDEX `IX_AbpUsers_DeleterUserId`(`DeleterUserId`) USING BTREE,
  INDEX `IX_AbpUsers_LastModifierUserId`(`LastModifierUserId`) USING BTREE,
  INDEX `IX_AbpUsers_TenantId_NormalizedEmailAddress`(`TenantId`, `NormalizedEmailAddress`) USING BTREE,
  INDEX `IX_AbpUsers_TenantId_NormalizedUserName`(`TenantId`, `NormalizedUserName`) USING BTREE,
  CONSTRAINT `FK_AbpUsers_AbpUsers_CreatorUserId` FOREIGN KEY (`CreatorUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpUsers_AbpUsers_DeleterUserId` FOREIGN KEY (`DeleterUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `FK_AbpUsers_AbpUsers_LastModifierUserId` FOREIGN KEY (`LastModifierUserId`) REFERENCES `abpusers` (`Id`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 27 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpusertokens
-- ----------------------------
DROP TABLE IF EXISTS `abpusertokens`;
CREATE TABLE `abpusertokens`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `TenantId` int(11) NULL DEFAULT NULL,
  `UserId` bigint(20) NOT NULL,
  `LoginProvider` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Name` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Value` varchar(512) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `ExpireDate` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpUserTokens_TenantId_UserId`(`TenantId`, `UserId`) USING BTREE,
  INDEX `IX_AbpUserTokens_UserId`(`UserId`) USING BTREE,
  CONSTRAINT `FK_AbpUserTokens_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `abpusers` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB AUTO_INCREMENT = 1 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpwebhookevents
-- ----------------------------
DROP TABLE IF EXISTS `abpwebhookevents`;
CREATE TABLE `abpwebhookevents`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `WebhookName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Data` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpwebhooksendattempts
-- ----------------------------
DROP TABLE IF EXISTS `abpwebhooksendattempts`;
CREATE TABLE `abpwebhooksendattempts`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `WebhookEventId` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `WebhookSubscriptionId` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `Response` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `ResponseStatusCode` int(11) NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE,
  INDEX `IX_AbpWebhookSendAttempts_WebhookEventId`(`WebhookEventId`) USING BTREE,
  CONSTRAINT `FK_AbpWebhookSendAttempts_AbpWebhookEvents_WebhookEventId` FOREIGN KEY (`WebhookEventId`) REFERENCES `abpwebhookevents` (`Id`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for abpwebhooksubscriptions
-- ----------------------------
DROP TABLE IF EXISTS `abpwebhooksubscriptions`;
CREATE TABLE `abpwebhooksubscriptions`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `TenantId` int(11) NULL DEFAULT NULL,
  `WebhookUri` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Secret` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `Webhooks` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Headers` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for filemanage
-- ----------------------------
DROP TABLE IF EXISTS `filemanage`;
CREATE TABLE `filemanage`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `Name` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `Module` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Description` varchar(250) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `RelativePath` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL,
  `CutImage` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Score` int(20) NULL DEFAULT NULL,
  `TimeLength` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `FileType` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `SportType` bigint(20) NULL DEFAULT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  `Size` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `IsActive` tinyint(1) NULL DEFAULT NULL,
  `InspectedPath` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 202 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for inspectvideo
-- ----------------------------
DROP TABLE IF EXISTS `inspectvideo`;
CREATE TABLE `inspectvideo`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `SportType` bigint(20) NOT NULL,
  `EffectiveNum` float NOT NULL,
  `VideoName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Duration` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `VideoImage` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `FileStr` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `FileID` bigint(20) NULL DEFAULT NULL,
  `IsInspected` int(11) NOT NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 9 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for sporthistory
-- ----------------------------
DROP TABLE IF EXISTS `sporthistory`;
CREATE TABLE `sporthistory`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `SportType` bigint(20) NOT NULL,
  `EffectiveNum` float NOT NULL,
  `FileStr` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `FileId` bigint(20) NULL DEFAULT NULL,
  `VideoName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `VideoImage` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Duration` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  `IsInspected` int(1) NOT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 103 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for sporttype
-- ----------------------------
DROP TABLE IF EXISTS `sporttype`;
CREATE TABLE `sporttype`  (
  `Id` bigint(20) NOT NULL AUTO_INCREMENT,
  `SportTypeName` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CountingRule` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CountingUnit` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Level` int(11) NOT NULL,
  `GoalCount` float NOT NULL,
  `EstimatedTime` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `TrainingObjectives` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `TrainingContent` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `TrainingRules` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `VideoId` char(36) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `VideoStr` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Color` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `Image` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  `PythonFileName` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL COMMENT '对应的脚本解析文件名字',
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 8 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for test
-- ----------------------------
DROP TABLE IF EXISTS `test`;
CREATE TABLE `test`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `Name` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for userinfo
-- ----------------------------
DROP TABLE IF EXISTS `userinfo`;
CREATE TABLE `userinfo`  (
  `Id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `UserId` bigint(20) NULL DEFAULT NULL,
  `UserName` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Gender` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `PhoneNumber` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `HeadPortrait` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Height` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `Weight` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL DEFAULT NULL,
  `SelfIntroduction` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NULL,
  `CreationTime` datetime(6) NOT NULL,
  `CreatorUserId` bigint(20) NULL DEFAULT NULL,
  `LastModificationTime` datetime(6) NULL DEFAULT NULL,
  `LastModifierUserId` bigint(20) NULL DEFAULT NULL,
  `IsDeleted` tinyint(1) NOT NULL,
  `DeleterUserId` bigint(20) NULL DEFAULT NULL,
  `DeletionTime` datetime(6) NULL DEFAULT NULL,
  PRIMARY KEY (`Id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_general_ci ROW_FORMAT = Dynamic;

SET FOREIGN_KEY_CHECKS = 1;
