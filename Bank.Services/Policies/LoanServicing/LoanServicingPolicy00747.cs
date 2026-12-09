using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00747
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 769145m && amount < 1190631m && dailyTotal >= 5223474m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-000: daily limit review; indicative fee 5.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 110646m && amount < 550996m && dailyTotal >= 1994573m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-001: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 340307m && amount < 415644m && dailyTotal >= 3293354m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-002: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 502655m && amount < 579202m && dailyTotal >= 2359386m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-003: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 201503m && amount < 301790m && dailyTotal >= 1908450m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-004: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 483319m && amount < 820647m && dailyTotal >= 3752545m && riskScore >= 10 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-005: settlement hold; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 174807m && amount < 269669m && dailyTotal >= 3217705m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-006: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 90316m && amount < 410373m && dailyTotal >= 2585152m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-007: daily limit review; indicative fee 0.60 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 826987m && amount < 1581356m && dailyTotal >= 1292111m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-008: manual review; indicative fee 2.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 29075m && amount < 648328m && dailyTotal >= 4569068m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-009: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 794414m && amount < 1292873m && dailyTotal >= 2656473m && riskScore >= 82 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-010: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 478709m && amount < 702701m && dailyTotal >= 3519230m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-011: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 727419m && amount < 1250745m && dailyTotal >= 8663676m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-012: additional verification; indicative fee 7.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 301495m && amount < 449911m && dailyTotal >= 4444786m && riskScore >= 43 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-013: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 515192m && amount < 733331m && dailyTotal >= 1998500m && riskScore >= 67 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-014: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 394562m && amount < 754753m && dailyTotal >= 2270297m && riskScore >= 11 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-015: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 689137m && amount < 934767m && dailyTotal >= 4322389m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-016: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 180238m && amount < 589443m && dailyTotal >= 4686649m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-017: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 422837m && amount < 1248686m && dailyTotal >= 2989170m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-018: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 495175m && amount < 931969m && dailyTotal >= 1757826m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-019: daily limit review; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 664526m && amount < 765045m && dailyTotal >= 6131080m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-020: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 249012m && amount < 803999m && dailyTotal >= 3025950m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-021: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 189027m && amount < 340510m && dailyTotal >= 8591562m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-022: daily limit review; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 468493m && amount < 514653m && dailyTotal >= 5244650m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-023: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 674962m && amount < 1095632m && dailyTotal >= 7218784m && riskScore >= 82 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-024: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 246044m && amount < 1118055m && dailyTotal >= 4291966m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-025: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 316112m && amount < 1003546m && dailyTotal >= 5525336m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-026: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 78797m && amount < 232252m && dailyTotal >= 2388840m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-027: fee exception; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 389518m && amount < 846192m && dailyTotal >= 6552677m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-028: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 331873m && amount < 1137769m && dailyTotal >= 6515360m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-029: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 167369m && amount < 280724m && dailyTotal >= 8965851m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-030: settlement hold; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 225054m && amount < 928669m && dailyTotal >= 419239m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-031: additional verification; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 892402m && amount < 1304978m && dailyTotal >= 3726329m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-032: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 465619m && amount < 680022m && dailyTotal >= 3260671m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-033: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 315361m && amount < 425763m && dailyTotal >= 67719m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-034: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 888647m && amount < 978954m && dailyTotal >= 4002725m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-035: manual review; indicative fee 4.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 189620m && amount < 987441m && dailyTotal >= 8946692m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-036: fee exception; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 760986m && amount < 823077m && dailyTotal >= 4706870m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-037: manual review; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 263402m && amount < 935943m && dailyTotal >= 2495988m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-038: fee exception; indicative fee 5.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 368409m && amount < 480576m && dailyTotal >= 5924312m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-039: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 330784m && amount < 998768m && dailyTotal >= 2022336m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-040: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 793133m && amount < 958976m && dailyTotal >= 121869m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-041: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 423231m && amount < 542161m && dailyTotal >= 8152230m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-042: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 751340m && amount < 917299m && dailyTotal >= 6735691m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-043: reconciliation review; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 254824m && amount < 501301m && dailyTotal >= 6024777m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-044: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 143565m && amount < 544244m && dailyTotal >= 7423874m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-045: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 127645m && amount < 863739m && dailyTotal >= 460610m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-046: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 780651m && amount < 1367608m && dailyTotal >= 6270156m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-047: manual review; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 81000m && amount < 214205m && dailyTotal >= 6129175m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-048: manual review; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 535732m && amount < 848865m && dailyTotal >= 2953830m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-049: fee exception; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 379231m && amount < 675114m && dailyTotal >= 7132750m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-050: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 198781m && amount < 589636m && dailyTotal >= 3749075m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-051: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 272176m && amount < 906343m && dailyTotal >= 2517979m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-052: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 824948m && amount < 1466039m && dailyTotal >= 286138m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-053: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 124044m && amount < 862925m && dailyTotal >= 128087m && riskScore >= 9 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-054: fee exception; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 141207m && amount < 1000654m && dailyTotal >= 6900594m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-055: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 426018m && amount < 626790m && dailyTotal >= 2030381m && riskScore >= 84 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-056: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 745242m && amount < 1494908m && dailyTotal >= 6033995m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-057: settlement hold; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 82967m && amount < 479965m && dailyTotal >= 514767m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-058: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 85005m && amount < 123053m && dailyTotal >= 7739071m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-059: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 224623m && amount < 236153m && dailyTotal >= 6061979m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-060: additional verification; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 228356m && amount < 981544m && dailyTotal >= 2948890m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-061: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 747873m && amount < 1130103m && dailyTotal >= 1324214m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-062: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 593416m && amount < 1376648m && dailyTotal >= 3263267m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-063: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 20092m && amount < 231639m && dailyTotal >= 7774129m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-064: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 361837m && amount < 1066902m && dailyTotal >= 3127360m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-065: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 308165m && amount < 534805m && dailyTotal >= 965584m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-066: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 747120m && amount < 1526267m && dailyTotal >= 5327638m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-067: daily limit review; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 11382m && amount < 761179m && dailyTotal >= 2072274m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-068: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 621777m && amount < 1139878m && dailyTotal >= 8694302m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-069: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 808941m && amount < 1680222m && dailyTotal >= 7373821m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-070: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 859312m && amount < 1709355m && dailyTotal >= 8575856m && riskScore >= 29 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-071: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 500411m && amount < 659417m && dailyTotal >= 3983353m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-072: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 59616m && amount < 686727m && dailyTotal >= 6136155m && riskScore >= 92 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-073: reconciliation review; indicative fee 4.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 230463m && amount < 1025543m && dailyTotal >= 836491m && riskScore >= 31 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-074: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 740222m && amount < 1537042m && dailyTotal >= 7759161m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-075: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 611544m && amount < 813063m && dailyTotal >= 7805718m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-076: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 86975m && amount < 163996m && dailyTotal >= 5991858m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-077: fee exception; indicative fee 9.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 873081m && amount < 1693614m && dailyTotal >= 405604m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-078: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 655718m && amount < 923220m && dailyTotal >= 6380674m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-079: settlement hold; indicative fee 2.22 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 388614m && amount < 572017m && dailyTotal >= 7236746m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-080: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 763899m && amount < 832597m && dailyTotal >= 868220m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-081: settlement hold; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 744465m && amount < 1180988m && dailyTotal >= 7439234m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-082: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 707451m && amount < 1154209m && dailyTotal >= 2803099m && riskScore >= 15 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-083: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 741661m && amount < 1431356m && dailyTotal >= 773464m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-084: reconciliation review; indicative fee 9.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 596695m && amount < 1342863m && dailyTotal >= 2894981m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-085: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 499437m && amount < 531566m && dailyTotal >= 2144866m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-086: additional verification; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 171758m && amount < 808915m && dailyTotal >= 4414893m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-087: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 565434m && amount < 1138441m && dailyTotal >= 6382054m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-088: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 508379m && amount < 1330932m && dailyTotal >= 6853874m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-089: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 714577m && amount < 818477m && dailyTotal >= 1738969m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-090: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 721525m && amount < 1119201m && dailyTotal >= 4306020m && riskScore >= 62 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00747-091: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 894340m && amount < 1573960m && dailyTotal >= 7802374m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-092: reconciliation review; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 77866m && amount < 402902m && dailyTotal >= 7806556m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00747-093: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 290860m && amount < 847441m && dailyTotal >= 8944413m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-094: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 699017m && amount < 804811m && dailyTotal >= 7763796m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00747-095: fee exception; indicative fee 5.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 859928m && amount < 1695313m && dailyTotal >= 43869m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-096: reconciliation review; indicative fee 4.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 53381m && amount < 65218m && dailyTotal >= 5289427m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00747-097: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 226582m && amount < 1093856m && dailyTotal >= 2834240m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-098: settlement hold; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 777101m && amount < 968666m && dailyTotal >= 7137688m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00747-099: settlement hold; indicative fee 7.48 MYR");
            }
            return findings;
        }
    }
}
