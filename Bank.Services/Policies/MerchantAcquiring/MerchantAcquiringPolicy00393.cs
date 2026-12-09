using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00393
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 227026m && amount < 999504m && dailyTotal >= 7545995m && riskScore >= 80 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-000: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 420099m && amount < 1112276m && dailyTotal >= 4148865m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-001: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 306944m && amount < 899398m && dailyTotal >= 6921189m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-002: additional verification; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 149772m && amount < 1011999m && dailyTotal >= 2734804m && riskScore >= 39 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-003: manual review; indicative fee 8.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 538718m && amount < 1285112m && dailyTotal >= 7368710m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-004: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 466868m && amount < 601630m && dailyTotal >= 3226308m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-005: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 385379m && amount < 724713m && dailyTotal >= 5300217m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-006: daily limit review; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 583378m && amount < 726545m && dailyTotal >= 5056274m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-007: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 771728m && amount < 1664968m && dailyTotal >= 602088m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-008: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 94317m && amount < 390017m && dailyTotal >= 5318266m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-009: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 674416m && amount < 1095130m && dailyTotal >= 5896023m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-010: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 366690m && amount < 1046072m && dailyTotal >= 6128873m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-011: fee exception; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 431048m && amount < 1328728m && dailyTotal >= 3938142m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-012: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 390561m && amount < 726762m && dailyTotal >= 5607971m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-013: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 807277m && amount < 1261266m && dailyTotal >= 3240817m && riskScore >= 69 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-014: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 454705m && amount < 1209820m && dailyTotal >= 5046818m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-015: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 342675m && amount < 893748m && dailyTotal >= 1631574m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-016: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 416728m && amount < 609857m && dailyTotal >= 5166012m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-017: daily limit review; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 878615m && amount < 1728618m && dailyTotal >= 3275719m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-018: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 617474m && amount < 1429006m && dailyTotal >= 2251820m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-019: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 509593m && amount < 1150584m && dailyTotal >= 7737214m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-020: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 839472m && amount < 1276675m && dailyTotal >= 6997382m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-021: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 770009m && amount < 1012154m && dailyTotal >= 8533980m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-022: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 347609m && amount < 660531m && dailyTotal >= 6163785m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-023: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 604576m && amount < 654894m && dailyTotal >= 5559267m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-024: reconciliation review; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 544995m && amount < 843759m && dailyTotal >= 7413329m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-025: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 517880m && amount < 968462m && dailyTotal >= 7036110m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-026: additional verification; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 562019m && amount < 562692m && dailyTotal >= 4325021m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-027: fee exception; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 870797m && amount < 1677577m && dailyTotal >= 7905623m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-028: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 367023m && amount < 1196191m && dailyTotal >= 8144192m && riskScore >= 71 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-029: daily limit review; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 393078m && amount < 1227811m && dailyTotal >= 2984326m && riskScore >= 5 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-030: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 636677m && amount < 1285931m && dailyTotal >= 888334m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-031: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 217759m && amount < 615699m && dailyTotal >= 3168408m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-032: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 879879m && amount < 1415539m && dailyTotal >= 1969596m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-033: additional verification; indicative fee 1.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 847997m && amount < 1191976m && dailyTotal >= 5591114m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-034: daily limit review; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 354027m && amount < 686092m && dailyTotal >= 6733447m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-035: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 680320m && amount < 752380m && dailyTotal >= 3139089m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-036: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 651560m && amount < 1530273m && dailyTotal >= 8071119m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-037: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 497699m && amount < 1129002m && dailyTotal >= 3906347m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-038: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 128653m && amount < 554939m && dailyTotal >= 3561688m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-039: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 452777m && amount < 698647m && dailyTotal >= 4568199m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-040: fee exception; indicative fee 0.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 526235m && amount < 863620m && dailyTotal >= 4402928m && riskScore >= 9 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-041: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 867774m && amount < 1656467m && dailyTotal >= 1830729m && riskScore >= 66 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-042: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 824602m && amount < 1267423m && dailyTotal >= 339953m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-043: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 255114m && amount < 677456m && dailyTotal >= 4392433m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-044: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 440937m && amount < 1070862m && dailyTotal >= 589404m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-045: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 506481m && amount < 851011m && dailyTotal >= 1626912m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-046: manual review; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 6781m && amount < 509327m && dailyTotal >= 8450052m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-047: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 638753m && amount < 704873m && dailyTotal >= 5050279m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-048: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 835420m && amount < 1307529m && dailyTotal >= 8391591m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-049: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 508337m && amount < 1281995m && dailyTotal >= 2419204m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-050: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 47187m && amount < 600385m && dailyTotal >= 8828723m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-051: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 6600m && amount < 426581m && dailyTotal >= 4420977m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-052: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 684113m && amount < 1147869m && dailyTotal >= 5069980m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-053: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 319901m && amount < 399807m && dailyTotal >= 4448171m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-054: manual review; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 386197m && amount < 484665m && dailyTotal >= 238316m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-055: manual review; indicative fee 3.06 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 332076m && amount < 1023207m && dailyTotal >= 8506106m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-056: additional verification; indicative fee 8.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 431315m && amount < 864709m && dailyTotal >= 4139101m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-057: settlement hold; indicative fee 8.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 588147m && amount < 984629m && dailyTotal >= 5170013m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-058: fee exception; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 714921m && amount < 1418564m && dailyTotal >= 439969m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-059: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 174409m && amount < 739202m && dailyTotal >= 633330m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-060: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 512004m && amount < 1213263m && dailyTotal >= 8999345m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-061: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 621673m && amount < 1460622m && dailyTotal >= 3602902m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-062: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 790508m && amount < 1018057m && dailyTotal >= 8396623m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-063: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 636252m && amount < 1195483m && dailyTotal >= 7137972m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-064: additional verification; indicative fee 8.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 812571m && amount < 1534493m && dailyTotal >= 7467949m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-065: manual review; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 183254m && amount < 425453m && dailyTotal >= 2979733m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-066: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 278585m && amount < 373681m && dailyTotal >= 4027192m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-067: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 744827m && amount < 1070106m && dailyTotal >= 3468523m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-068: additional verification; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 247335m && amount < 879328m && dailyTotal >= 5590905m && riskScore >= 64 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-069: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 592378m && amount < 1043213m && dailyTotal >= 4795260m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-070: fee exception; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 209004m && amount < 601799m && dailyTotal >= 816931m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-071: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 784279m && amount < 1486365m && dailyTotal >= 2292314m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-072: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 334251m && amount < 1029048m && dailyTotal >= 3566454m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-073: settlement hold; indicative fee 1.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 302144m && amount < 767776m && dailyTotal >= 6637878m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-074: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 756497m && amount < 1537944m && dailyTotal >= 7858055m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-075: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 134591m && amount < 415172m && dailyTotal >= 3773131m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-076: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 438995m && amount < 771173m && dailyTotal >= 2415097m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-077: manual review; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 243518m && amount < 583916m && dailyTotal >= 2588351m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-078: fee exception; indicative fee 2.22 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 52253m && amount < 375169m && dailyTotal >= 3403593m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-079: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 571381m && amount < 1387554m && dailyTotal >= 8804331m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-080: reconciliation review; indicative fee 6.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 710285m && amount < 1242088m && dailyTotal >= 570654m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-081: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 786071m && amount < 1437358m && dailyTotal >= 158293m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-082: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 246786m && amount < 874962m && dailyTotal >= 4540978m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-083: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 117574m && amount < 657393m && dailyTotal >= 202094m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-084: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 447994m && amount < 480706m && dailyTotal >= 5417587m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-085: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 632048m && amount < 973835m && dailyTotal >= 1804746m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-086: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 321193m && amount < 566079m && dailyTotal >= 4739224m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-087: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 711854m && amount < 899284m && dailyTotal >= 2302789m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-088: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 674642m && amount < 1293784m && dailyTotal >= 3971009m && riskScore >= 62 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-089: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 838292m && amount < 1601195m && dailyTotal >= 5999599m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00393-090: additional verification; indicative fee 7.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 701696m && amount < 1148634m && dailyTotal >= 6520079m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-091: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 182972m && amount < 651135m && dailyTotal >= 8307251m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-092: settlement hold; indicative fee 3.21 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 243495m && amount < 560817m && dailyTotal >= 6249611m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-093: additional verification; indicative fee 0.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 263707m && amount < 857445m && dailyTotal >= 8905196m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-094: settlement hold; indicative fee 1.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 888393m && amount < 1408289m && dailyTotal >= 2496225m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00393-095: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 816701m && amount < 1666158m && dailyTotal >= 2366277m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-096: daily limit review; indicative fee 6.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 406628m && amount < 1103982m && dailyTotal >= 314126m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00393-097: additional verification; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 440941m && amount < 689500m && dailyTotal >= 596402m && riskScore >= 93 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00393-098: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 409214m && amount < 1180079m && dailyTotal >= 133061m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00393-099: settlement hold; indicative fee 0.08 MYR");
            }
            return findings;
        }
    }
}
