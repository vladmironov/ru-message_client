-- admin_service.scoped_data определение

-- Drop table

-- DROP TABLE admin_service.scoped_data;

-- Это тестовые варианты

CREATE SCHEMA IF NOT EXISTS admin_service;

CREATE TABLE admin_service.scoped_data (
	userlogin varchar NOT NULL,
	usercode varchar NOT NULL,
	userverify bool NULL,
	userpassword varchar NOT NULL,
	timecode timestamptz NULL,
	CONSTRAINT scoped_data_unique UNIQUE (userlogin)
);

CREATE TABLE admin_service.use_data (
	"name" varchar NOT NULL,
	phonenumber varchar NULL, 
	email varchar NULL,
	username varchar NULL,
	user_id varchar NULL,
	"password" varchar NOT NULL,
	confirm_conditions bool NOT NULL,
	user_photo varchar NULL,
	create_account timestamptz NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS use_data_email_uq
    ON admin_service.use_data (lower(email))
    WHERE email IS NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS use_data_phone_uq
    ON admin_service.use_data (phonenumber)
    WHERE phonenumber IS NOT NULL;