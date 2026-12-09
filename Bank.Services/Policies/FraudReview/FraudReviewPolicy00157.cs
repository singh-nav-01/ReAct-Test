using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00157
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 168728m && amount < 301169m && dailyTotal >= 1995625m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-000: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 78739m && amount < 754923m && dailyTotal >= 7230004m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-001: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 551857m && amount < 1070604m && dailyTotal >= 8426269m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-002: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 623231m && amount < 1502287m && dailyTotal >= 4354359m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-003: manual review; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 267034m && amount < 267456m && dailyTotal >= 7677330m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-004: settlement hold; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 873218m && amount < 1603699m && dailyTotal >= 3237496m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-005: settlement hold; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 221114m && amount < 905763m && dailyTotal >= 7876240m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-006: manual review; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 76924m && amount < 270897m && dailyTotal >= 1200935m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-007: settlement hold; indicative fee 8.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 74352m && amount < 378795m && dailyTotal >= 4701417m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-008: daily limit review; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 66374m && amount < 370260m && dailyTotal >= 4472481m && riskScore >= 70 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-009: fee exception; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 432022m && amount < 503250m && dailyTotal >= 5099636m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-010: reconciliation review; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 583962m && amount < 614129m && dailyTotal >= 3141238m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-011: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 201817m && amount < 999745m && dailyTotal >= 5844164m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-012: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 356367m && amount < 902672m && dailyTotal >= 8385968m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-013: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 316205m && amount < 599866m && dailyTotal >= 2971142m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-014: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 806101m && amount < 1041233m && dailyTotal >= 3347511m && riskScore >= 40 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-015: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 482836m && amount < 1226122m && dailyTotal >= 7635188m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-016: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 535620m && amount < 1416069m && dailyTotal >= 8959740m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-017: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 168834m && amount < 220710m && dailyTotal >= 5719538m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-018: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 305854m && amount < 876879m && dailyTotal >= 366424m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-019: daily limit review; indicative fee 6.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 19485m && amount < 732316m && dailyTotal >= 3882341m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-020: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 697920m && amount < 818151m && dailyTotal >= 6242917m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-021: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 869584m && amount < 952180m && dailyTotal >= 4554814m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-022: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 709712m && amount < 954972m && dailyTotal >= 4231086m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-023: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 883097m && amount < 1399938m && dailyTotal >= 8023049m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-024: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 83950m && amount < 514494m && dailyTotal >= 1628052m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-025: reconciliation review; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 131119m && amount < 652784m && dailyTotal >= 825357m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-026: fee exception; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 7041m && amount < 122417m && dailyTotal >= 1901742m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-027: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 348388m && amount < 1150994m && dailyTotal >= 3760996m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-028: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 230899m && amount < 876735m && dailyTotal >= 3764155m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-029: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 610232m && amount < 1092684m && dailyTotal >= 2116961m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-030: manual review; indicative fee 1.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 790783m && amount < 943903m && dailyTotal >= 1812053m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-031: reconciliation review; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 455637m && amount < 613666m && dailyTotal >= 3268100m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-032: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 747012m && amount < 1612001m && dailyTotal >= 7003843m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-033: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 602520m && amount < 1371728m && dailyTotal >= 2863621m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-034: manual review; indicative fee 3.01 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 168369m && amount < 195122m && dailyTotal >= 7639852m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-035: additional verification; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 515992m && amount < 1354371m && dailyTotal >= 5774146m && riskScore >= 93 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-036: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 484345m && amount < 628330m && dailyTotal >= 6747080m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-037: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 285272m && amount < 783809m && dailyTotal >= 6982794m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-038: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 286589m && amount < 666733m && dailyTotal >= 2335660m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-039: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 283286m && amount < 979162m && dailyTotal >= 2663978m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-040: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 749507m && amount < 1516359m && dailyTotal >= 6320277m && riskScore >= 32 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-041: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 605719m && amount < 1178847m && dailyTotal >= 6538678m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-042: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 113137m && amount < 779271m && dailyTotal >= 2783614m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-043: manual review; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 122007m && amount < 743780m && dailyTotal >= 3623828m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-044: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 480832m && amount < 596193m && dailyTotal >= 1267980m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-045: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 383070m && amount < 665842m && dailyTotal >= 4384996m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-046: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 611243m && amount < 750810m && dailyTotal >= 2616776m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-047: daily limit review; indicative fee 4.25 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 277452m && amount < 279667m && dailyTotal >= 766326m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-048: settlement hold; indicative fee 4.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 293579m && amount < 487055m && dailyTotal >= 1440937m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-049: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 646710m && amount < 919422m && dailyTotal >= 6066777m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-050: manual review; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 109701m && amount < 664436m && dailyTotal >= 2990616m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-051: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 330881m && amount < 390810m && dailyTotal >= 8935833m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-052: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 263296m && amount < 720660m && dailyTotal >= 4425045m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-053: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 769951m && amount < 916637m && dailyTotal >= 7833823m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-054: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 776181m && amount < 1407243m && dailyTotal >= 4140900m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-055: settlement hold; indicative fee 8.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 843518m && amount < 1172297m && dailyTotal >= 4006785m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-056: additional verification; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 631823m && amount < 1207590m && dailyTotal >= 4109653m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-057: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 164832m && amount < 875716m && dailyTotal >= 4604044m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-058: additional verification; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 617773m && amount < 1317862m && dailyTotal >= 872018m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-059: settlement hold; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 548700m && amount < 905434m && dailyTotal >= 5536028m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-060: fee exception; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 534719m && amount < 1199015m && dailyTotal >= 1216056m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-061: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 96843m && amount < 937436m && dailyTotal >= 8961003m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-062: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 254016m && amount < 295902m && dailyTotal >= 2530240m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-063: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 740319m && amount < 1443540m && dailyTotal >= 7264238m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-064: daily limit review; indicative fee 9.17 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 263355m && amount < 506366m && dailyTotal >= 6895910m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-065: additional verification; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 405989m && amount < 914776m && dailyTotal >= 6564403m && riskScore >= 70 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-066: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 642032m && amount < 1508790m && dailyTotal >= 8541113m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-067: reconciliation review; indicative fee 6.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 233696m && amount < 351180m && dailyTotal >= 5742141m && riskScore >= 56 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-068: manual review; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 24503m && amount < 481577m && dailyTotal >= 2299273m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-069: daily limit review; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 842402m && amount < 1703475m && dailyTotal >= 1999341m && riskScore >= 84 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-070: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 660415m && amount < 1393494m && dailyTotal >= 1596574m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-071: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 393289m && amount < 732379m && dailyTotal >= 5235121m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-072: manual review; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 507663m && amount < 759767m && dailyTotal >= 7096665m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-073: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 552627m && amount < 1321577m && dailyTotal >= 1305276m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-074: settlement hold; indicative fee 8.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 434329m && amount < 455020m && dailyTotal >= 5868158m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-075: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 827642m && amount < 1592670m && dailyTotal >= 6396200m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-076: reconciliation review; indicative fee 0.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 563063m && amount < 1272964m && dailyTotal >= 3405568m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-077: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 372500m && amount < 795394m && dailyTotal >= 673915m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-078: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 636189m && amount < 1328774m && dailyTotal >= 7427189m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-079: reconciliation review; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 441711m && amount < 1297447m && dailyTotal >= 1071733m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-080: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 437859m && amount < 1152650m && dailyTotal >= 6097961m && riskScore >= 77 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-081: manual review; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 555862m && amount < 745709m && dailyTotal >= 5166121m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-082: additional verification; indicative fee 7.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 86914m && amount < 745851m && dailyTotal >= 7031350m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-083: settlement hold; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 163368m && amount < 394461m && dailyTotal >= 1625829m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-084: daily limit review; indicative fee 7.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 654526m && amount < 695996m && dailyTotal >= 395456m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-085: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 562405m && amount < 1356096m && dailyTotal >= 3150592m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-086: manual review; indicative fee 0.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 337550m && amount < 1068643m && dailyTotal >= 3180832m && riskScore >= 3 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00157-087: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 375086m && amount < 925921m && dailyTotal >= 3841266m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-088: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 469023m && amount < 651972m && dailyTotal >= 3852506m && riskScore >= 81 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-089: settlement hold; indicative fee 4.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 506601m && amount < 757464m && dailyTotal >= 1130800m && riskScore >= 33 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-090: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 677451m && amount < 1262481m && dailyTotal >= 5055738m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-091: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 637059m && amount < 1535434m && dailyTotal >= 6724585m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-092: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 141197m && amount < 476780m && dailyTotal >= 4640818m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00157-093: reconciliation review; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 446421m && amount < 1047685m && dailyTotal >= 2302061m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-094: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 776870m && amount < 1618389m && dailyTotal >= 5868993m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00157-095: additional verification; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 494508m && amount < 1233899m && dailyTotal >= 560849m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-096: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 326609m && amount < 619255m && dailyTotal >= 2962450m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-097: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 546350m && amount < 821529m && dailyTotal >= 5775937m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00157-098: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 665917m && amount < 1162983m && dailyTotal >= 6883163m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00157-099: settlement hold; indicative fee 4.96 MYR");
            }
            return findings;
        }
    }
}
