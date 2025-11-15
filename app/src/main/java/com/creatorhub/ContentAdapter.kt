package com.creatorhub

import android.content.Context
import android.content.Intent
import android.view.LayoutInflater
import android.view.ViewGroup
import androidx.recyclerview.widget.RecyclerView
import com.squareup.picasso.Picasso
import com.creatorhub.databinding.ContentItemBinding

class ContentAdapter(
    private val context: Context,
    private val contentList: List<Content>
) : RecyclerView.Adapter<ContentAdapter.ContentViewHolder>() {

    inner class ContentViewHolder(private val binding: ContentItemBinding) :
        RecyclerView.ViewHolder(binding.root) {

        fun bind(content: Content) {
            binding.apply {
                title.text = content.title
                description.text = content.description
                type.text = content.type

                // Load thumbnail with Picasso
                Picasso.get()
                    .load(content.thumbnailUrl)
                    .placeholder(android.R.drawable.ic_menu_gallery)
                    .error(android.R.drawable.ic_menu_close_clear_cancel)
                    .into(thumbnail)

                // Set button text based on type
                actionButton.text = when (content.type) {
                    "Filme" -> "Assistir"
                    "Jogo Android" -> "Jogar"
                    else -> "Abrir"
                }

                // Handle click
                root.setOnClickListener {
                    val intent = Intent(context, DetailActivity::class.java).apply {
                        putExtra("content_id", content.id)
                        putExtra("title", content.title)
                        putExtra("description", content.description)
                        putExtra("thumbnail_url", content.thumbnailUrl)
                        putExtra("type", content.type)
                        putExtra("category", content.category)
                        putExtra("content_url", content.contentUrl)
                    }
                    context.startActivity(intent)
                }

                actionButton.setOnClickListener {
                    handleAction(content)
                }
            }
        }

        private fun handleAction(content: Content) {
            when (content.type) {
                "Filme" -> {
                    val intent = Intent(context, PlayerActivity::class.java).apply {
                        putExtra("video_url", content.contentUrl)
                        putExtra("title", content.title)
                    }
                    context.startActivity(intent)
                }
                "Jogo Android" -> {
                    val intent = Intent(Intent.ACTION_VIEW).apply {
                        data = android.net.Uri.parse(content.contentUrl)
                    }
                    context.startActivity(intent)
                }
                else -> {
                    val intent = Intent(Intent.ACTION_VIEW).apply {
                        data = android.net.Uri.parse(content.contentUrl)
                    }
                    context.startActivity(intent)
                }
            }
        }
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ContentViewHolder {
        val binding = ContentItemBinding.inflate(
            LayoutInflater.from(parent.context),
            parent,
            false
        )
        return ContentViewHolder(binding)
    }

    override fun onBindViewHolder(holder: ContentViewHolder, position: Int) {
        holder.bind(contentList[position])
    }

    override fun getItemCount(): Int = contentList.size
}
