create table "Animals" (
    "Id" serial primary key ,
    "Name" text not null,
    "Species" text not null,
    "Gender" int not null,
    "BirthDate" date,
    "Description" text,
    "PhotoPath" text
);
