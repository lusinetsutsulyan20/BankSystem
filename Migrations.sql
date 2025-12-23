CREATE TABLE customer
(
	"id" serial PRIMARY KEY,
	"full_name" varchar NOT NULL,
	"email" varchar NOT NULL UNIQUE,
	"amount" decimal(20, 2) NOT NULL DEFAULT 0 CHECK (amount >= 0),
	"created_at" timestamp NOT NULL,
	"updated_at" timestamp NOT NULL
);


CREATE TABLE history
(
	"id" serial PRIMARY KEY,
	"sender_id" integer  REFERENCES "customer"("id"),
	"receiver_id" integer REFERENCES "customer"("id"),
	"created_at" timestamp NOT NULL,
	"updated_at" timestamp NOT NULL,
	"type" varchar NOT NULL
);