create database if not exists Hospital;
use Hospital;

create table if not exists Medico
(
 idMedico int auto_increment primary key,
 crmMedico char (6) unique not null,
 nomeMedico varchar (50) not null,
 especialidade varchar (50) not null,
 celularMedico varchar (11) not null, 
 emailMedico varchar (150) not null,
 nascMedico date not null
) Engine = "InnoDB";

create table if not exists Paciente 
(
 idPaciente int auto_increment primary key,
 cpfPaciente varchar (11) unique not null,
 nomePaciente varchar (50) not null,
 nascPaciente date not null,
 fotoPaciente longblob,
 generoPaciente varchar (9) not null
) Engine = "InnoDB";

create table if not exists Agendamento 
(
 idAgend int auto_increment primary key,
 codAgend int not null,
 DataAgend datetime not null,
 StatusAgend varchar(20) not null default 'Agendado',
 idMedico_Agend int null,
 idPaciente_Agend int not null,
 foreign key (idMedico_Agend) REFERENCES Medico (idMedico),
 foreign key (idPaciente_Agend) REFERENCES Paciente (idPaciente)
) Engine = "InnoDB";

create table if not exists Atendimento
(
 idAtend int auto_increment primary key,
 DataAtend datetime default current_timestamp,
 CodAgend int not null,
 descAtend varchar (500) not null,
 idMedico_Atend int not null,
 idPaciente_Atend int not null,
 idAgend_Atend int not null,
 foreign key (idMedico_Atend) REFERENCES Medico (idMedico),
 foreign key (idPaciente_Atend) REFERENCES Paciente (idPaciente),
 foreign key (idAgend_Atend) REFERENCES Agendamento (idAgend)
)  Engine = "InnoDB";

Select
   a.idAgend,
   a.dataAgend,
   p.cpfPaciente,
   p.nomePaciente,
   p.nascPaciente,
   p.generoPaciente,
   p.fotoPaciente,
   m.nomeMedico,
   m.especialidade,
   m.celularMedico
From Agendamento a
Inner Join Paciente p on a.idPaciente_Agend = p.idPaciente
Inner Join Medico m on a.idMedico_Agend = m.idMedico;



USE Hospital;

INSERT INTO Medico
(crmMedico, nomeMedico, especialidade, celularMedico, emailMedico, nascMedico)
VALUES
('100001', 'Carlos Almeida', 'Cardiologia', '11987650001', 'carlos@example.com', '1980-05-12'),
('100002', 'Mariana Santos', 'Pediatria', '11987650002', 'mariana@example.com', '1985-08-23'),
('100003', 'Ricardo Oliveira', 'Ortopedia', '11987650003', 'ricardo@example.com', '1978-03-15'),
('100004', 'Fernanda Costa', 'Dermatologia', '11987650004', 'fernanda@example.com', '1990-11-07'),
('100005', 'Roberto Lima', 'Neurologia', '11987650005', 'roberto@example.com', '1975-06-19'),
('100006', 'Juliana Pereira', 'Ginecologia', '11987650006', 'juliana@example.com', '1988-02-14'),
('100007', 'André Rodrigues', 'Oftalmologia', '11987650007', 'andre@example.com', '1982-09-30'),
('100008', 'Patrícia Gomes', 'Clínica Geral', '11987650008', 'patricia@example.com', '1992-04-25'),
('100009', 'Marcelo Ribeiro', 'Psiquiatria', '11987650009', 'marcelo@example.com', '1983-12-10'),
('100010', 'Camila Martins', 'Endocrinologia', '11987650010', 'camila@example.com', '1991-07-18');

INSERT INTO Paciente
(cpfPaciente, nomePaciente, nascPaciente, fotoPaciente, generoPaciente)
VALUES
('00000000001', 'Lucas Ferreira', '2000-04-15', NULL, 'Masculino'),
('00000000002', 'Ana Beatriz Souza', '1998-07-22', NULL, 'Feminino'),
('00000000003', 'Pedro Henrique Silva', '1985-01-10', NULL, 'Masculino'),
('00000000004', 'Maria Eduarda Rocha', '2005-09-18', NULL, 'Feminino'),
('00000000005', 'João Gabriel Mendes', '1970-12-05', NULL, 'Masculino'),
('00000000006', 'Isabela Carvalho', '1995-03-28', NULL, 'Feminino'),
('00000000007', 'Matheus Barbosa', '2002-06-12', NULL, 'Masculino'),
('00000000008', 'Larissa Fernandes', '1989-11-30', NULL, 'Feminino'),
('00000000009', 'Felipe Moreira', '1978-08-09', NULL, 'Masculino'),
('00000000010', 'Amanda Teixeira', '2001-02-17', NULL, 'Feminino');

INSERT INTO Agendamento
(codAgend, DataAgend, StatusAgend, idMedico_Agend, idPaciente_Agend)
VALUES
(
    1001,
    '2026-12-01 08:00:00',
    'Agendado',
    (SELECT idMedico FROM Medico WHERE crmMedico = '100001'),
    (SELECT idPaciente FROM Paciente WHERE cpfPaciente = '00000000001')
),
(
    1002,
    '2026-12-01 09:30:00',
    'Agendado',
    (SELECT idMedico FROM Medico WHERE crmMedico = '100004'),
    (SELECT idPaciente FROM Paciente WHERE cpfPaciente = '00000000002')
),
(
    1003,
    '2026-12-02 10:00:00',
    'Agendado',
    (SELECT idMedico FROM Medico WHERE crmMedico = '100003'),
    (SELECT idPaciente FROM Paciente WHERE cpfPaciente = '00000000003')
),
(
    1004,
    '2026-12-02 14:00:00',
    'Agendado',
    (SELECT idMedico FROM Medico WHERE crmMedico = '100008'),
    (SELECT idPaciente FROM Paciente WHERE cpfPaciente = '00000000004')
),
(
    1005,
    '2026-12-03 15:30:00',
    'Agendado',
    (SELECT idMedico FROM Medico WHERE crmMedico = '100005'),
    (SELECT idPaciente FROM Paciente WHERE cpfPaciente = '00000000005')
);