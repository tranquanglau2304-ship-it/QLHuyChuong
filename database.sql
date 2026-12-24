CREATE DATABASE QL_HUYCHUONG;
GO
USE QL_HUYCHUONG;
GO
CREATE TABLE VanDongVien(
  MaVDV nvarchar(10) NOT NULL PRIMARY KEY,
  TenVDV nvarchar(100) NOT NULL,
  GioiTinh bit NOT NULL,          -- 1: Nam, 0: Nữ
  QuocGia nvarchar(50) NOT NULL);
CREATE TABLE NoiDungThiDau(
  MaNoiDung int IDENTITY PRIMARY KEY,
  TenNoiDung nvarchar(100) NOT NULL,
  MonThi nvarchar(50) NULL);
CREATE TABLE HuyChuong(
  MaHuyChuong int IDENTITY PRIMARY KEY,
  MaVDV nvarchar(10) NOT NULL REFERENCES VanDongVien(MaVDV),
  MaNoiDung int NOT NULL REFERENCES NoiDungThiDau(MaNoiDung),
  LoaiHuyChuong nvarchar(20) NULL,
  UNIQUE(MaVDV, MaNoiDung));
