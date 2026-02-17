CREATE TABLE rooms (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    game_type_id UUID NOT NULL REFERENCES game_types(id) ON DELETE CASCADE,
    host_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    name VARCHAR(100),
    code VARCHAR(8) UNIQUE,
    status VARCHAR(20) DEFAULT 'waiting' CHECK (status IN ('waiting', 'starting', 'in_progress', 'finished', 'cancelled')),
    is_private BOOLEAN DEFAULT FALSE,
    password_hash VARCHAR(255),
    max_players INT NOT NULL,
    min_elo INT,
    max_elo INT,
    settings JSONB DEFAULT '{}',
    created_at TIMESTAMPTZ DEFAULT now(),
    updated_at TIMESTAMPTZ DEFAULT now()
);

CREATE INDEX idx_rooms_status ON rooms (status);
CREATE INDEX idx_rooms_game_type ON rooms (game_type_id, status);
CREATE INDEX idx_rooms_code ON rooms (code) WHERE code IS NOT NULL;
