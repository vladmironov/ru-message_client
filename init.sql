-- admin_service.scoped_data определение

-- Drop table

-- DROP TABLE admin_service.scoped_data;

-- Это тестовые варианты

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