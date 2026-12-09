using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00212
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 366565m && amount < 463592m && dailyTotal >= 786361m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-000: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 602000m && amount < 1283137m && dailyTotal >= 1875234m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-001: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 106330m && amount < 779659m && dailyTotal >= 6551905m && riskScore >= 47 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-002: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 194589m && amount < 609389m && dailyTotal >= 2938608m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-003: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 372966m && amount < 790093m && dailyTotal >= 8406481m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-004: fee exception; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 327391m && amount < 521097m && dailyTotal >= 2532727m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-005: reconciliation review; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 423102m && amount < 978374m && dailyTotal >= 4600899m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-006: daily limit review; indicative fee 1.08 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 274006m && amount < 355423m && dailyTotal >= 1919595m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-007: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 252577m && amount < 317178m && dailyTotal >= 2321560m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-008: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 181671m && amount < 1051523m && dailyTotal >= 5506058m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-009: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 16131m && amount < 436162m && dailyTotal >= 2208959m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-010: fee exception; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 104093m && amount < 725978m && dailyTotal >= 7464707m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-011: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 467487m && amount < 1334238m && dailyTotal >= 8616977m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-012: settlement hold; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 681227m && amount < 1256885m && dailyTotal >= 282780m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-013: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 675983m && amount < 1377791m && dailyTotal >= 3625779m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-014: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 770441m && amount < 1102502m && dailyTotal >= 725474m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-015: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 389483m && amount < 641281m && dailyTotal >= 5233591m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-016: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 48818m && amount < 55814m && dailyTotal >= 433891m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-017: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 718860m && amount < 1241597m && dailyTotal >= 7884670m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-018: additional verification; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 869501m && amount < 1693791m && dailyTotal >= 6593980m && riskScore >= 53 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-019: settlement hold; indicative fee 8.04 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 643534m && amount < 1164475m && dailyTotal >= 7964576m && riskScore >= 18 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-020: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 148582m && amount < 902255m && dailyTotal >= 830239m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-021: daily limit review; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 320459m && amount < 499855m && dailyTotal >= 5955043m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-022: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 693704m && amount < 1535762m && dailyTotal >= 2337294m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-023: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 656441m && amount < 1236963m && dailyTotal >= 7017472m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-024: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 588591m && amount < 929884m && dailyTotal >= 8892482m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-025: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 602634m && amount < 776898m && dailyTotal >= 2462083m && riskScore >= 99 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-026: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 807617m && amount < 1222521m && dailyTotal >= 8335263m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-027: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 396282m && amount < 562701m && dailyTotal >= 4815190m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-028: settlement hold; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 842067m && amount < 1444052m && dailyTotal >= 3191389m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-029: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 768176m && amount < 1200743m && dailyTotal >= 764317m && riskScore >= 86 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-030: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 211379m && amount < 287946m && dailyTotal >= 89109m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-031: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 148478m && amount < 674549m && dailyTotal >= 7255849m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-032: daily limit review; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 283471m && amount < 966450m && dailyTotal >= 4460802m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-033: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 174585m && amount < 254920m && dailyTotal >= 4971551m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-034: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 75224m && amount < 106351m && dailyTotal >= 3646572m && riskScore >= 68 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-035: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 59233m && amount < 125190m && dailyTotal >= 6546583m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-036: fee exception; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 385073m && amount < 446321m && dailyTotal >= 7052010m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-037: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 789235m && amount < 1004724m && dailyTotal >= 3443405m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-038: daily limit review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 630836m && amount < 1192830m && dailyTotal >= 2424685m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-039: daily limit review; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 73573m && amount < 828454m && dailyTotal >= 5162476m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-040: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 189010m && amount < 480172m && dailyTotal >= 980564m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-041: settlement hold; indicative fee 5.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 745355m && amount < 1522297m && dailyTotal >= 1023306m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-042: additional verification; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 424142m && amount < 718873m && dailyTotal >= 1279382m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-043: manual review; indicative fee 1.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 715237m && amount < 1178280m && dailyTotal >= 3365564m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-044: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 897034m && amount < 1268384m && dailyTotal >= 5948490m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-045: fee exception; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 859104m && amount < 1664188m && dailyTotal >= 8387626m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-046: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 123521m && amount < 477769m && dailyTotal >= 1129087m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-047: daily limit review; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 414971m && amount < 1129909m && dailyTotal >= 4522834m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-048: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 257796m && amount < 925098m && dailyTotal >= 1240287m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-049: daily limit review; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 326579m && amount < 872831m && dailyTotal >= 6054584m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-050: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 241647m && amount < 879430m && dailyTotal >= 6704077m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-051: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 211136m && amount < 460230m && dailyTotal >= 8706958m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-052: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 120851m && amount < 823374m && dailyTotal >= 6176702m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-053: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 893874m && amount < 1407269m && dailyTotal >= 2868744m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-054: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 828212m && amount < 1726746m && dailyTotal >= 6994970m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-055: fee exception; indicative fee 5.92 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 679923m && amount < 964932m && dailyTotal >= 5075686m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-056: manual review; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 553457m && amount < 1280535m && dailyTotal >= 6008848m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-057: fee exception; indicative fee 0.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 861927m && amount < 1550163m && dailyTotal >= 6312723m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-058: additional verification; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 790118m && amount < 1508006m && dailyTotal >= 4706063m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-059: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 471126m && amount < 760803m && dailyTotal >= 2514253m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-060: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 101664m && amount < 296709m && dailyTotal >= 5855474m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-061: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 188411m && amount < 662002m && dailyTotal >= 2750453m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-062: additional verification; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 796894m && amount < 1332495m && dailyTotal >= 2234656m && riskScore >= 67 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-063: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 380109m && amount < 980419m && dailyTotal >= 4055372m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-064: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 631325m && amount < 1168320m && dailyTotal >= 3280018m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-065: manual review; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 36403m && amount < 296884m && dailyTotal >= 5924387m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-066: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 430460m && amount < 474180m && dailyTotal >= 5024823m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-067: manual review; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 684747m && amount < 1560756m && dailyTotal >= 8543352m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-068: fee exception; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 47508m && amount < 95782m && dailyTotal >= 5465624m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-069: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 607773m && amount < 1085992m && dailyTotal >= 6947146m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-070: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 857573m && amount < 1461984m && dailyTotal >= 4913457m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-071: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 699136m && amount < 1006386m && dailyTotal >= 1590220m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-072: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 47102m && amount < 84285m && dailyTotal >= 8489888m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-073: manual review; indicative fee 3.25 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 146348m && amount < 295349m && dailyTotal >= 3285327m && riskScore >= 75 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-074: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 253606m && amount < 761316m && dailyTotal >= 34287m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-075: manual review; indicative fee 9.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 493859m && amount < 662648m && dailyTotal >= 4285428m && riskScore >= 48 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-076: additional verification; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 125022m && amount < 817478m && dailyTotal >= 5932659m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-077: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 360784m && amount < 536615m && dailyTotal >= 7047537m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-078: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 268590m && amount < 714738m && dailyTotal >= 1921461m && riskScore >= 23 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-079: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 587196m && amount < 1125965m && dailyTotal >= 214551m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-080: manual review; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 289062m && amount < 848133m && dailyTotal >= 3918085m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-081: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 355886m && amount < 1103898m && dailyTotal >= 5219297m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-082: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 782908m && amount < 825759m && dailyTotal >= 2476997m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-083: reconciliation review; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 226070m && amount < 302274m && dailyTotal >= 161646m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-084: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 347486m && amount < 542858m && dailyTotal >= 476903m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-085: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 583399m && amount < 687170m && dailyTotal >= 5533491m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-086: settlement hold; indicative fee 6.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 602957m && amount < 902978m && dailyTotal >= 5742901m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-087: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 739083m && amount < 1060276m && dailyTotal >= 1622991m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00212-088: daily limit review; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 16157m && amount < 672970m && dailyTotal >= 8993049m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-089: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 315950m && amount < 751254m && dailyTotal >= 1909710m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-090: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 352786m && amount < 519784m && dailyTotal >= 907995m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00212-091: additional verification; indicative fee 9.23 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 633529m && amount < 1235134m && dailyTotal >= 1940864m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-092: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 215382m && amount < 1012696m && dailyTotal >= 5826943m && riskScore >= 59 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-093: fee exception; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 673604m && amount < 1108880m && dailyTotal >= 5028664m && riskScore >= 44 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-094: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 750424m && amount < 1122678m && dailyTotal >= 5712677m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00212-095: additional verification; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 170557m && amount < 1001794m && dailyTotal >= 5003888m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-096: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 31625m && amount < 493202m && dailyTotal >= 2151125m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00212-097: additional verification; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 80834m && amount < 567229m && dailyTotal >= 8205441m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-098: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 845092m && amount < 1046536m && dailyTotal >= 1333580m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00212-099: settlement hold; indicative fee 3.31 MYR");
            }
            return findings;
        }
    }
}
