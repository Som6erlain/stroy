create table roles (
	id serial primary key,
	name varchar(255) unique not null
);

create table users (
	id serial primary key,
	role_id integer not null,
	surname varchar(255) not null,
	name varchar(255) not null,
	patronymic varchar(255) not null,
	login varchar(255) not null,
	password varchar(255) not null,

	foreign key (role_id) references roles (id)
);

create table product_naming (
	id serial primary key,
	name varchar(255) unique not null
);

create table measure_units (
	id serial primary key,
	name varchar(255) unique not null
);

create table suppliers (
	id serial primary key,
	name varchar(255) unique not null
);

create table manufacturers (
	id serial primary key,
	name varchar(255) unique not null
);

create table categories (
	id serial primary key,
	name varchar(255) unique not null
);

create table products (
	id serial primary key,
	article varchar(255) unique not null,
	name_id integer not null,
	measure_unit_id integer not null,
	price numeric not null default 1,
	supplier_id integer not null,
	manufacturer_id integer not null,
	category_id integer not null,
	discount integer not null default 0,
	quantity integer not null default 0,
	description text not null,
	image varchar(255),

	foreign key (name_id) references product_naming (id),
	foreign key (measure_unit_id) references measure_units (id),
	foreign key (supplier_id) references suppliers (id),
	foreign key (manufacturer_id) references manufacturers (id),
	foreign key (category_id) references categories (id)
);

create table pickup_points (
	id serial primary key,
	post_index varchar(6) not null,
	city varchar(255) not null,
	street varchar(255) not null,
	house varchar(10) not null
);

create table statuses (
	id serial primary key,
	name varchar(255) unique not null
);

create table orders (
	id serial primary key,
	order_date date not null default NOW(),
	delivery_date date not null,
	pickup_point_id integer not null,
	user_id integer not null,
	code varchar(255) not null,
	status_id integer not null,

	foreign key (pickup_point_id) references pickup_points (id),
	foreign key (user_id) references users (id),
	foreign key (status_id) references statuses (id)
);

create table orders_products (
	id serial primary key,
	order_id integer not null,
	product_id integer not null,
	quantity integer not null default 1,

	foreign key (order_id) references orders (id),
	foreign key (product_id) references products (id)
);








