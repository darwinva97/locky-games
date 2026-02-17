CREATE TABLE game_sessions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    room_id UUID REFERENCES rooms(id) ON DELETE SET NULL,
    game_type_id UUID NOT NULL REFERENCES game_types(id),
    status VARCHAR(20) DEFAULT 'active' CHECK (status IN ('active', 'paused', 'finished', 'aborted')),
    winner_id UUID REFERENCES users(id),
    is_draw BOOLEAN DEFAULT FALSE,
    current_turn_user_id UUID REFERENCES users(id),
    turn_number INT DEFAULT 0,
    game_state JSONB DEFAULT '{}',
    settings JSONB DEFAULT '{}',
    started_at TIMESTAMPTZ DEFAULT now(),
    finished_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ DEFAULT now()
);

CREATE INDEX idx_game_sessions_status ON game_sessions (status);
CREATE INDEX idx_game_sessions_game_type ON game_sessions (game_type_id);
CREATE INDEX idx_game_sessions_room ON game_sessions (room_id);
