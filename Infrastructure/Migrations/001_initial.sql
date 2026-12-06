CREATE TABLE deal_statuses (
    id integer PRIMARY KEY,
    status varchar(255) NOT NULL UNIQUE
);
INSERT INTO deal_statuses (id, status) VALUES
    (1, 'TalkingStage'), (2, 'DiscussionStage'), (3, 'OpenForDevelopment'),
    (4, 'InDevelopment'), (5, 'AwaitingApproval'), (6, 'Completed'), (7, 'Archived');

CREATE TABLE deals (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    title varchar(255) NOT NULL,
    customer varchar(255) NOT NULL,
    description text NOT NULL,
    estimated_deadline date NOT NULL,
    status integer NOT NULL REFERENCES deal_statuses(id),
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE module_complexities (
    id integer PRIMARY KEY,
    complexity varchar(255) NOT NULL UNIQUE
);
INSERT INTO module_complexities (id, complexity) VALUES
    (1, 'PlugAndPlay'), (2, 'ConfigurationNeeded'), (3, 'CustomIntegration');
CREATE TABLE modules (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name varchar(255) NOT NULL UNIQUE,
    complexity integer NOT NULL REFERENCES module_complexities(id)
);

CREATE TABLE requirement_types (
    id integer PRIMARY KEY,
    type varchar(255) NOT NULL UNIQUE
);
INSERT INTO requirement_types (id, type) VALUES
    (1, 'Functional'), (2, 'Technical'), (3, 'NonFunctional');
CREATE TABLE requirement_priorities (
    id integer PRIMARY KEY,
    priority varchar(255) NOT NULL UNIQUE
);
INSERT INTO requirement_priorities (id, priority) VALUES
    (1, 'Low'), (2, 'Medium'), (3, 'High');
CREATE TABLE requirements (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    deal_id uuid NOT NULL REFERENCES deals(id) ON DELETE CASCADE,
    title varchar(255) NOT NULL,
    description text NOT NULL,
    type integer NOT NULL REFERENCES requirement_types(id),
    priority integer NOT NULL REFERENCES requirement_priorities(id),
    deadline date
);
CREATE TABLE modules_requirements (
    module_id uuid NOT NULL REFERENCES modules(id),
    requirement_id uuid NOT NULL REFERENCES requirements(id) ON DELETE CASCADE,
    PRIMARY KEY (module_id, requirement_id)
);
CREATE TABLE messages (
    id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    requirement_id uuid NOT NULL REFERENCES requirements(id) ON DELETE CASCADE,
    author varchar(255) NOT NULL,
    text text NOT NULL,
    send_at timestamptz NOT NULL DEFAULT now(),
    requested_deadline date,
    deadline_adapted boolean NOT NULL DEFAULT false
);
CREATE INDEX messages_requirement_sent_idx ON messages (requirement_id, send_at DESC, id DESC);
