-- admin_service.scoped_data определение

-- Drop table

-- DROP TABLE admin_service.scoped_data;

CREATE SCHEMA IF NOT EXISTS admin_service;

CREATE TABLE admin_service.scoped_data (
	userlogin varchar NOT NULL,
	usercode varchar NOT NULL,
	userverify bool NULL,
	user_id varchar(24) NOT NULL,
	userpassword varchar NOT NULL,
	confpassword varchar NOT NULL,
	confconditions bool NULL,
	timecode timestamptz NULL,
	photo_url varchar NULL,
	CONSTRAINT scoped_data_unique UNIQUE (userlogin)
);