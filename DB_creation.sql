CREATE DATABASE manufacture_practice;
-- Connect to manufacture_practice;

CREATE TABLE customer(
	Id INT PRIMARY KEY GENERATED ALWAYS AS IDENTITY NOT NULL,
	Name varchar(50) NOT NULL,
	customer_code varchar(10) NOT NULL UNIQUE,
	enabled BOOLEAN DEFAULT TRUE,
	updated TimesTAMP NOT NULL DEFAULT NOW(),
	updated_by varchar(50) NOT NULL
);

CREATE TABLE raw_material(
	id INT PRIMARY KEY GENERATED ALWAYS AS IDENTITY NOT NULL,
	part_number varchar(30) NOT NULL UNIQUE,
	description varchar(100) NOT NULL,
	on_hand_qty decimal(10,2) NOT NULL,
	unit_of_measure varchar(5) NOT NULL 
		CHECK(unit_of_measure IN ('EA', 'KG', 'M')),
	enabled BOOLEAN DEFAULT TRUE,
	updated TIMESTAMP NOT NULL DEFAULT NOW(),
	updated_by varchar(50) NOT NULL
);


CREATE TABLE wip(
	Id INT PRIMARY KEY GENERATED ALWAYS AS IDENTITY NOT NULL,
	serial_number varchar(30) NOT NULL UNIQUE,
	work_order varchar(20) NOT NULL,
	customer_id INT NOT NULL REFERENCES customer(id),
	part_number varchar(30) NOT NULL,
	operation varchar(20) NOT NULL
		CHECK(operation IN ('Assembly', 'Test', 'Packing')),
	status varchar(20) NOT NULL
		CHECK(status IN ('InProcess', 'OnHold', 'Completed')),
	enabled BOOLEAN DEFAULT TRUE,
	updated TIMESTAMP NOT NULL DEFAULT NOW(),
	updated_by varchar(50) NOT NULL
);

CREATE TABLE wip_raw_material(
	wip_id INT NOT NULL REFERENCES wip(id),
	raw_material_id INT NOT NULL REFERENCES raw_material(id),
	quantity_used INT NOT NULL,
	updated TimesTAMP NOT NULL DEFAULT NOW(),
	updated_by varchar(50) NOT NULL,
	PRIMARY KEY(wip_id, raw_material_id)
);