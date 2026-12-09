using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00542
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 767470m && amount < 1062595m && dailyTotal >= 3038839m && riskScore >= 55 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-000: settlement hold; indicative fee 1.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 855933m && amount < 1683340m && dailyTotal >= 4684535m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-001: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 811377m && amount < 1048443m && dailyTotal >= 6564250m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-002: fee exception; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 473321m && amount < 889373m && dailyTotal >= 4724807m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-003: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 652285m && amount < 907676m && dailyTotal >= 1458498m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-004: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 138148m && amount < 457721m && dailyTotal >= 7916748m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-005: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 351897m && amount < 591658m && dailyTotal >= 275056m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-006: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 678565m && amount < 933091m && dailyTotal >= 6147789m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-007: manual review; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 835246m && amount < 1000635m && dailyTotal >= 3132693m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-008: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 555441m && amount < 1313903m && dailyTotal >= 5079569m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-009: daily limit review; indicative fee 9.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 572576m && amount < 1301491m && dailyTotal >= 2677242m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-010: additional verification; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 790355m && amount < 1673953m && dailyTotal >= 4705993m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-011: reconciliation review; indicative fee 2.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 142342m && amount < 570177m && dailyTotal >= 5730781m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-012: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 810431m && amount < 1407465m && dailyTotal >= 275610m && riskScore >= 65 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-013: manual review; indicative fee 1.56 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 498396m && amount < 1398147m && dailyTotal >= 7202574m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-014: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 373798m && amount < 966774m && dailyTotal >= 8464849m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-015: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 583256m && amount < 1218064m && dailyTotal >= 5145176m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-016: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 388291m && amount < 759226m && dailyTotal >= 2754876m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-017: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 174078m && amount < 799629m && dailyTotal >= 8393869m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-018: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 606941m && amount < 932468m && dailyTotal >= 7449215m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-019: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 560801m && amount < 1014818m && dailyTotal >= 1303560m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-020: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 565587m && amount < 832881m && dailyTotal >= 5531900m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-021: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 861085m && amount < 1516702m && dailyTotal >= 591326m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-022: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 413225m && amount < 807976m && dailyTotal >= 3591494m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-023: manual review; indicative fee 9.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 717986m && amount < 1212238m && dailyTotal >= 7986379m && riskScore >= 54 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-024: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 307495m && amount < 1010210m && dailyTotal >= 8480644m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-025: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 555535m && amount < 665610m && dailyTotal >= 4856487m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-026: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 365118m && amount < 773197m && dailyTotal >= 623440m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-027: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 859784m && amount < 1160027m && dailyTotal >= 3349316m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-028: settlement hold; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 40170m && amount < 80887m && dailyTotal >= 2456899m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-029: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 529002m && amount < 743682m && dailyTotal >= 15864m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-030: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 241566m && amount < 317091m && dailyTotal >= 4341037m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-031: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 342433m && amount < 579960m && dailyTotal >= 5885255m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-032: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 735927m && amount < 1116499m && dailyTotal >= 8836013m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-033: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 859906m && amount < 988779m && dailyTotal >= 2299327m && riskScore >= 21 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-034: additional verification; indicative fee 0.24 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 45311m && amount < 272824m && dailyTotal >= 3504734m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-035: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 226748m && amount < 1065869m && dailyTotal >= 3122357m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-036: additional verification; indicative fee 2.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 719022m && amount < 1391957m && dailyTotal >= 6209777m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-037: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 70640m && amount < 481651m && dailyTotal >= 2892484m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-038: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 777286m && amount < 1235013m && dailyTotal >= 1407033m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-039: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 384874m && amount < 660741m && dailyTotal >= 850022m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-040: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 408735m && amount < 648353m && dailyTotal >= 3223352m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-041: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 470395m && amount < 957195m && dailyTotal >= 7059860m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-042: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 244587m && amount < 967835m && dailyTotal >= 4489518m && riskScore >= 26 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-043: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 157628m && amount < 802443m && dailyTotal >= 2522621m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-044: manual review; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 380373m && amount < 418491m && dailyTotal >= 4663915m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-045: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 154229m && amount < 356173m && dailyTotal >= 5761248m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-046: settlement hold; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 272128m && amount < 997493m && dailyTotal >= 5332810m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-047: settlement hold; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 267884m && amount < 954016m && dailyTotal >= 703543m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-048: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 567812m && amount < 1060777m && dailyTotal >= 6375151m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-049: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 183228m && amount < 527792m && dailyTotal >= 412567m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-050: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 838988m && amount < 990653m && dailyTotal >= 8852499m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-051: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 463086m && amount < 778517m && dailyTotal >= 5627084m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-052: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 464265m && amount < 759107m && dailyTotal >= 4411791m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-053: manual review; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 162989m && amount < 985838m && dailyTotal >= 6254597m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-054: manual review; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 244715m && amount < 245812m && dailyTotal >= 4571686m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-055: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 817789m && amount < 1096760m && dailyTotal >= 300448m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-056: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 662297m && amount < 925716m && dailyTotal >= 3098319m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-057: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 646232m && amount < 780307m && dailyTotal >= 4489434m && riskScore >= 28 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-058: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 715471m && amount < 786990m && dailyTotal >= 6091756m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-059: daily limit review; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 551101m && amount < 1323036m && dailyTotal >= 1049614m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-060: additional verification; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 693280m && amount < 1259040m && dailyTotal >= 4658970m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-061: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 756152m && amount < 773119m && dailyTotal >= 3965267m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-062: manual review; indicative fee 1.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 341716m && amount < 439387m && dailyTotal >= 3347601m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-063: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 158408m && amount < 271440m && dailyTotal >= 2825880m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-064: manual review; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 351511m && amount < 1203815m && dailyTotal >= 8841817m && riskScore >= 88 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-065: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 187846m && amount < 921535m && dailyTotal >= 2027953m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-066: additional verification; indicative fee 6.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 451615m && amount < 959548m && dailyTotal >= 117189m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-067: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 630856m && amount < 764408m && dailyTotal >= 1459963m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-068: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 300184m && amount < 580904m && dailyTotal >= 8096192m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-069: reconciliation review; indicative fee 7.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 692975m && amount < 805890m && dailyTotal >= 501789m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-070: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 116474m && amount < 849767m && dailyTotal >= 2756866m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-071: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 556672m && amount < 881156m && dailyTotal >= 7311322m && riskScore >= 25 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-072: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 680270m && amount < 1249477m && dailyTotal >= 1500869m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-073: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 669666m && amount < 1141818m && dailyTotal >= 2422328m && riskScore >= 91 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-074: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 110138m && amount < 233306m && dailyTotal >= 3386442m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-075: daily limit review; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 346310m && amount < 365748m && dailyTotal >= 5402206m && riskScore >= 39 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-076: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 530016m && amount < 857370m && dailyTotal >= 1393837m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-077: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 91979m && amount < 363668m && dailyTotal >= 7354253m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-078: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 859256m && amount < 1164844m && dailyTotal >= 7615529m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-079: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 490657m && amount < 1310382m && dailyTotal >= 3680936m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-080: fee exception; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 605918m && amount < 739727m && dailyTotal >= 130098m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-081: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 538851m && amount < 1182136m && dailyTotal >= 5012069m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-082: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 98440m && amount < 508995m && dailyTotal >= 8606528m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-083: reconciliation review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 502466m && amount < 646576m && dailyTotal >= 1255665m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-084: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 537549m && amount < 796711m && dailyTotal >= 8151808m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-085: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 785368m && amount < 1162406m && dailyTotal >= 329397m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-086: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 460027m && amount < 861531m && dailyTotal >= 1567295m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-087: manual review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 177407m && amount < 577908m && dailyTotal >= 3924209m && riskScore >= 19 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00542-088: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 531571m && amount < 1171501m && dailyTotal >= 8502831m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-089: manual review; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 807686m && amount < 1589383m && dailyTotal >= 7053835m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-090: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 472006m && amount < 1350295m && dailyTotal >= 567505m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-091: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 183940m && amount < 343247m && dailyTotal >= 4720129m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-092: manual review; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 273699m && amount < 1103547m && dailyTotal >= 4762725m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-093: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 319477m && amount < 939429m && dailyTotal >= 6361145m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-094: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 33905m && amount < 132663m && dailyTotal >= 7433552m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-095: settlement hold; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 252791m && amount < 1132514m && dailyTotal >= 8269039m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00542-096: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 469839m && amount < 1354654m && dailyTotal >= 5948882m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00542-097: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 886698m && amount < 1362691m && dailyTotal >= 39808m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00542-098: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 377160m && amount < 1157555m && dailyTotal >= 4670016m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00542-099: daily limit review; indicative fee 9.55 MYR");
            }
            return findings;
        }
    }
}
