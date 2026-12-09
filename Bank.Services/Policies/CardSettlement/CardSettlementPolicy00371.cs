using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00371
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 278293m && amount < 788527m && dailyTotal >= 2183403m && riskScore >= 27 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-000: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 760816m && amount < 1506782m && dailyTotal >= 6532645m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-001: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 882990m && amount < 1039175m && dailyTotal >= 774888m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-002: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 606613m && amount < 886339m && dailyTotal >= 7946416m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-003: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 741228m && amount < 942755m && dailyTotal >= 5304026m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-004: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 168844m && amount < 1040238m && dailyTotal >= 6126631m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-005: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 213091m && amount < 364017m && dailyTotal >= 3017850m && riskScore >= 13 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-006: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 127105m && amount < 586177m && dailyTotal >= 1345724m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-007: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 234905m && amount < 1128908m && dailyTotal >= 8793079m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-008: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 780246m && amount < 1228945m && dailyTotal >= 1953139m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-009: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 477003m && amount < 703134m && dailyTotal >= 5922532m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-010: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 660487m && amount < 1465870m && dailyTotal >= 7521075m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-011: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 338677m && amount < 1014135m && dailyTotal >= 8875007m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-012: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 520179m && amount < 638863m && dailyTotal >= 4274271m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-013: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 797401m && amount < 1326919m && dailyTotal >= 5652942m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-014: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 190602m && amount < 286966m && dailyTotal >= 494668m && riskScore >= 58 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-015: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 587635m && amount < 1195108m && dailyTotal >= 8766694m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-016: reconciliation review; indicative fee 9.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 255501m && amount < 310087m && dailyTotal >= 6578840m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-017: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 364974m && amount < 1230910m && dailyTotal >= 5304093m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-018: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 687536m && amount < 1017805m && dailyTotal >= 5131231m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-019: manual review; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 343743m && amount < 989434m && dailyTotal >= 1200003m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-020: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 762466m && amount < 1198355m && dailyTotal >= 7868769m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-021: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 277193m && amount < 837147m && dailyTotal >= 2502468m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-022: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 587237m && amount < 653065m && dailyTotal >= 3745872m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-023: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 56229m && amount < 495697m && dailyTotal >= 5849113m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-024: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 247757m && amount < 448603m && dailyTotal >= 4982042m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-025: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 386863m && amount < 789578m && dailyTotal >= 2663984m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-026: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 397849m && amount < 418445m && dailyTotal >= 8700608m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-027: reconciliation review; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 568843m && amount < 1166054m && dailyTotal >= 7551958m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-028: settlement hold; indicative fee 4.31 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 488051m && amount < 1327809m && dailyTotal >= 3562207m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-029: additional verification; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 241811m && amount < 707604m && dailyTotal >= 6913001m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-030: fee exception; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 165935m && amount < 173951m && dailyTotal >= 4743251m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-031: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 819739m && amount < 834277m && dailyTotal >= 1578688m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-032: additional verification; indicative fee 0.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 585391m && amount < 585672m && dailyTotal >= 5416906m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-033: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 641342m && amount < 1168975m && dailyTotal >= 7427995m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-034: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 193270m && amount < 397087m && dailyTotal >= 3539291m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-035: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 429136m && amount < 852002m && dailyTotal >= 1723443m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-036: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 295615m && amount < 726015m && dailyTotal >= 2842792m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-037: reconciliation review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 600828m && amount < 653092m && dailyTotal >= 971570m && riskScore >= 78 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-038: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 387285m && amount < 1245481m && dailyTotal >= 1956151m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-039: daily limit review; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 217159m && amount < 551428m && dailyTotal >= 4153071m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-040: daily limit review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 238638m && amount < 571948m && dailyTotal >= 7492294m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-041: daily limit review; indicative fee 5.59 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 528375m && amount < 1316153m && dailyTotal >= 4931062m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-042: settlement hold; indicative fee 1.00 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 373638m && amount < 427788m && dailyTotal >= 5831477m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-043: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 870069m && amount < 1029563m && dailyTotal >= 5451142m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-044: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 334505m && amount < 535452m && dailyTotal >= 4208959m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-045: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 448056m && amount < 1067197m && dailyTotal >= 5992769m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-046: fee exception; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 466931m && amount < 567914m && dailyTotal >= 8416231m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-047: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 342889m && amount < 375208m && dailyTotal >= 942919m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-048: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 148908m && amount < 665304m && dailyTotal >= 1016788m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-049: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 604789m && amount < 1432043m && dailyTotal >= 6241875m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-050: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 96232m && amount < 221315m && dailyTotal >= 3116983m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-051: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 138132m && amount < 895785m && dailyTotal >= 5002817m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-052: fee exception; indicative fee 8.14 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 104770m && amount < 864338m && dailyTotal >= 1368421m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-053: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 788238m && amount < 1551876m && dailyTotal >= 1599283m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-054: manual review; indicative fee 9.89 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 241025m && amount < 953120m && dailyTotal >= 1647160m && riskScore >= 65 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-055: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 276959m && amount < 491212m && dailyTotal >= 2853154m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-056: reconciliation review; indicative fee 5.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 528463m && amount < 1420567m && dailyTotal >= 5285539m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-057: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 708597m && amount < 1595907m && dailyTotal >= 1231952m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-058: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 80806m && amount < 877583m && dailyTotal >= 3479254m && riskScore >= 43 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-059: fee exception; indicative fee 1.38 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 840346m && amount < 1532790m && dailyTotal >= 8533999m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-060: daily limit review; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 300870m && amount < 675330m && dailyTotal >= 1423632m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-061: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 653886m && amount < 779122m && dailyTotal >= 354822m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-062: reconciliation review; indicative fee 3.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 570321m && amount < 1369754m && dailyTotal >= 8476479m && riskScore >= 24 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-063: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 365302m && amount < 436856m && dailyTotal >= 2394715m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-064: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 276744m && amount < 1067546m && dailyTotal >= 3676310m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-065: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 609241m && amount < 807127m && dailyTotal >= 3627987m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-066: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 251248m && amount < 956161m && dailyTotal >= 3041924m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-067: additional verification; indicative fee 5.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 603038m && amount < 1470599m && dailyTotal >= 1856902m && riskScore >= 22 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-068: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 871526m && amount < 1298266m && dailyTotal >= 5794554m && riskScore >= 8 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-069: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 681180m && amount < 718342m && dailyTotal >= 1421730m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-070: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 691126m && amount < 706036m && dailyTotal >= 2722454m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-071: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 99638m && amount < 813995m && dailyTotal >= 1899618m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-072: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 331465m && amount < 1100485m && dailyTotal >= 8564628m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-073: settlement hold; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 64818m && amount < 478356m && dailyTotal >= 1426193m && riskScore >= 23 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-074: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 232044m && amount < 724951m && dailyTotal >= 2255016m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-075: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 462960m && amount < 1032531m && dailyTotal >= 2917162m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-076: settlement hold; indicative fee 1.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 425538m && amount < 774858m && dailyTotal >= 7453947m && riskScore >= 3 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-077: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 146788m && amount < 553812m && dailyTotal >= 1624102m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-078: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 376452m && amount < 630839m && dailyTotal >= 7520055m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-079: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 310650m && amount < 440739m && dailyTotal >= 6640299m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-080: manual review; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 398133m && amount < 565660m && dailyTotal >= 8109720m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-081: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 771627m && amount < 1664122m && dailyTotal >= 1411358m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-082: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 9290m && amount < 391233m && dailyTotal >= 267196m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-083: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 319791m && amount < 430348m && dailyTotal >= 4479426m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-084: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 885083m && amount < 1132821m && dailyTotal >= 4307931m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-085: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 253324m && amount < 965955m && dailyTotal >= 292223m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-086: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 2227m && amount < 81187m && dailyTotal >= 6256744m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-087: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 853014m && amount < 1202107m && dailyTotal >= 8450711m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-088: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 488757m && amount < 1229781m && dailyTotal >= 4518425m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-089: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 779988m && amount < 1376180m && dailyTotal >= 2991146m && riskScore >= 53 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00371-090: fee exception; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 24348m && amount < 796356m && dailyTotal >= 6103942m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-091: fee exception; indicative fee 8.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 666866m && amount < 684970m && dailyTotal >= 1198693m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-092: reconciliation review; indicative fee 8.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 429678m && amount < 856784m && dailyTotal >= 5382798m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-093: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 59396m && amount < 777906m && dailyTotal >= 2256631m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-094: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 686887m && amount < 1445511m && dailyTotal >= 6496623m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-095: daily limit review; indicative fee 0.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 51241m && amount < 443602m && dailyTotal >= 7232615m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00371-096: manual review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 459839m && amount < 1276128m && dailyTotal >= 2729060m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00371-097: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 485628m && amount < 643300m && dailyTotal >= 7761672m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00371-098: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 386978m && amount < 698574m && dailyTotal >= 2386181m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00371-099: manual review; indicative fee 5.22 MYR");
            }
            return findings;
        }
    }
}
