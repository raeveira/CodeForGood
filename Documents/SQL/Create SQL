-- tables maken

CREATE TABLE deal_statuses (
    id SERIAL PRIMARY KEY,
    status VARCHAR(255) UNIQUE
);

CREATE TABLE deals (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    title VARCHAR(255) NOT NULL,
    customer VARCHAR(255) NOT NULL,
    description TEXT,
    estimated_deadline DATE,
    status INT NOT NULL REFERENCES deal_statuses(id),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE module_complexities (
    id SERIAL PRIMARY KEY,
    complexity VARCHAR(255) UNIQUE
);

CREATE TABLE modules (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(255) NOT NULL UNIQUE,
    complexity INT NOT NULL REFERENCES module_complexities(id)
);

CREATE TABLE requirement_types (
    id SERIAL PRIMARY KEY,
    type VARCHAR(255) UNIQUE
);

CREATE TABLE requirement_priorities (
    id SERIAL PRIMARY KEY,
    priority VARCHAR(255) UNIQUE
);

CREATE TABLE requirements (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    deal_id UUID NOT NULL REFERENCES deals(id),
    title VARCHAR(255) NOT NULL,
    description TEXT NOT NULL,
    type INT NOT NULL REFERENCES requirement_types(id),
    priority INT NOT NULL REFERENCES requirement_priorities(id),
    deadline DATE,

    UNIQUE (title, deal_id)
);

CREATE TABLE modules_requirements (
    id SERIAL PRIMARY KEY,
    module_id UUID NOT NULL REFERENCES modules(id),
    requirement_id UUID NOT NULL REFERENCES requirements(id),

    UNIQUE (module_id, requirement_id)
);

CREATE TABLE messages (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    requirement_id UUID NOT NULL REFERENCES requirements(id),
    author VARCHAR(255) NOT NULL,
    text TEXT NOT NULL,
    send_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    requested_deadline DATE,
    deadline_adapted BOOL
);


-- enumeration seeding

INSERT INTO deal_statuses (status) VALUES
('TalkingStage'),
('DiscussionStage'),
('OpenForDevelopment'),
('InDevelopment'),
('AwaitingApproval'),
('Completed'),
('Archived');

INSERT INTO module_complexities (complexity) VALUES
('PlugAndPlay'),
('ConfigurationNeeded'),
('CustomIntegration');

INSERT INTO requirement_types (type) VALUES
('Functional'),
('Technical'),
('NonFunctional');

INSERT INTO requirement_priorities (priority) VALUES
('Low'),
('Medium'),
('High');
