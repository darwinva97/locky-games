CREATE TABLE matchmaking_queue (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    game_type_id UUID NOT NULL REFERENCES game_types(id) ON DELETE CASCADE,
    elo_rating INT NOT NULL,
    elo_range INT DEFAULT 200,
    status VARCHAR(20) DEFAULT 'searching' CHECK (status IN ('searching', 'matched', 'cancelled', 'expired')),
    matched_room_id UUID REFERENCES rooms(id),
    queued_at TIMESTAMPTZ DEFAULT now(),
    expires_at TIMESTAMPTZ DEFAULT now() + INTERVAL '5 minutes',
    UNIQUE (user_id, game_type_id, status)
);

CREATE INDEX idx_matchmaking_searching ON matchmaking_queue (game_type_id, elo_rating, status) WHERE status = 'searching';
