package com.creatorhub

import android.content.Intent
import android.net.Uri
import android.os.Bundle
import androidx.appcompat.app.AppCompatActivity
import com.squareup.picasso.Picasso
import com.creatorhub.databinding.ActivityDetailBinding

class DetailActivity : AppCompatActivity() {

    private lateinit var binding: ActivityDetailBinding

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        binding = ActivityDetailBinding.inflate(layoutInflater)
        setContentView(binding.root)

        // Get data from intent
        val title = intent.getStringExtra("title") ?: "Sem Título"
        val description = intent.getStringExtra("description") ?: ""
        val thumbnailUrl = intent.getStringExtra("thumbnail_url") ?: ""
        val type = intent.getStringExtra("type") ?: ""
        val category = intent.getStringExtra("category") ?: ""
        val contentUrl = intent.getStringExtra("content_url") ?: ""

        // Set data to UI
        binding.detailTitle.text = title
        binding.detailDescription.text = description
        binding.detailType.text = type
        binding.detailCategory.text = "Categoria: $category"

        // Load poster image
        Picasso.get()
            .load(thumbnailUrl)
            .placeholder(android.R.drawable.ic_menu_gallery)
            .error(android.R.drawable.ic_menu_close_clear_cancel)
            .into(binding.posterImage)

        // Set button text and action
        when (type) {
            "Filme" -> {
                binding.detailActionButton.text = "Assistir Agora"
                binding.detailActionButton.setOnClickListener {
                    val intent = Intent(this, PlayerActivity::class.java).apply {
                        putExtra("video_url", contentUrl)
                        putExtra("title", title)
                    }
                    startActivity(intent)
                }
            }
            "Jogo Android" -> {
                binding.detailActionButton.text = "Jogar Agora"
                binding.detailActionButton.setOnClickListener {
                    val intent = Intent(Intent.ACTION_VIEW).apply {
                        data = Uri.parse(contentUrl)
                    }
                    startActivity(intent)
                }
            }
            else -> {
                binding.detailActionButton.text = "Abrir"
                binding.detailActionButton.setOnClickListener {
                    val intent = Intent(Intent.ACTION_VIEW).apply {
                        data = Uri.parse(contentUrl)
                    }
                    startActivity(intent)
                }
            }
        }

        // Back button
        binding.backButton.setOnClickListener {
            finish()
        }
    }
}
