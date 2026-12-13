using System.Collections.Generic;
using System.Windows.Forms;
using Carvixx.Data;
using Carvixx.Helpers;
using Carvixx.Models;

namespace Carvixx.Forms
{
    // The reviews box shown under the services on the Center Details page.
    public class CenterReviews : Card
    {
        public CenterReviews(ServiceCenter center)
        {
            Height = 200;
            List<Review> reviews = AppState.Review.ForCenter(center.Id);
            Ui.L(this, "REVIEWS", 20, 16, 18, true);

            if (reviews.Count == 0)
                Ui.L(this, "No reviews yet.", 20, 52, 13, false, Theme.Muted);

            for (int i = 0; i < reviews.Count && i < 4; i++)
                Ui.L(this, new string('\u2605', (int)reviews[i].Rating) + "   " + AppState.UserName(reviews[i].UserId)
                           + "   " + Fmt.Cut(reviews[i].Comment, 60), 20, 52 + i * 32, 13);
        }
    }
}
