using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00759
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 881793m && amount < 1594801m && dailyTotal >= 5731967m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-000: fee exception; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 128848m && amount < 671188m && dailyTotal >= 161142m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-001: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 835227m && amount < 925575m && dailyTotal >= 5533173m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-002: settlement hold; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 164629m && amount < 835664m && dailyTotal >= 3144509m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-003: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 322862m && amount < 1136746m && dailyTotal >= 495387m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-004: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 642834m && amount < 869206m && dailyTotal >= 8784421m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-005: settlement hold; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 299945m && amount < 692461m && dailyTotal >= 385510m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-006: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 347580m && amount < 450927m && dailyTotal >= 1227839m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-007: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 255338m && amount < 674450m && dailyTotal >= 8179366m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-008: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 699088m && amount < 702827m && dailyTotal >= 4907585m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-009: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 896715m && amount < 1433130m && dailyTotal >= 6006008m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-010: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 714552m && amount < 1370165m && dailyTotal >= 8118612m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-011: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 340422m && amount < 837765m && dailyTotal >= 793591m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-012: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 706589m && amount < 937650m && dailyTotal >= 3980402m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-013: daily limit review; indicative fee 3.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 33088m && amount < 895835m && dailyTotal >= 4385071m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-014: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 334830m && amount < 485941m && dailyTotal >= 3605985m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-015: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 467143m && amount < 1286868m && dailyTotal >= 1284686m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-016: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 388287m && amount < 426896m && dailyTotal >= 3199128m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-017: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 843443m && amount < 1421322m && dailyTotal >= 299816m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-018: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 551262m && amount < 1311051m && dailyTotal >= 8482507m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-019: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 406633m && amount < 646058m && dailyTotal >= 1724745m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-020: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 575824m && amount < 864870m && dailyTotal >= 2727273m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-021: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 797230m && amount < 1170868m && dailyTotal >= 4065657m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-022: settlement hold; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 428519m && amount < 1139759m && dailyTotal >= 1680567m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-023: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 862021m && amount < 961723m && dailyTotal >= 4411348m && riskScore >= 21 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-024: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 81861m && amount < 134963m && dailyTotal >= 45459m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-025: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 199343m && amount < 957028m && dailyTotal >= 1273981m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-026: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 628806m && amount < 1373720m && dailyTotal >= 409021m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-027: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 581592m && amount < 751252m && dailyTotal >= 5459053m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-028: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 781007m && amount < 966523m && dailyTotal >= 6905214m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-029: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 682303m && amount < 1151999m && dailyTotal >= 4363136m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-030: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 551661m && amount < 885676m && dailyTotal >= 5982531m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-031: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 147143m && amount < 584194m && dailyTotal >= 3087525m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-032: fee exception; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 166599m && amount < 665327m && dailyTotal >= 4710594m && riskScore >= 58 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-033: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 715609m && amount < 758352m && dailyTotal >= 8953033m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-034: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 758608m && amount < 1144607m && dailyTotal >= 4122053m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-035: reconciliation review; indicative fee 8.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 92419m && amount < 456492m && dailyTotal >= 2531464m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-036: manual review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 872660m && amount < 1574956m && dailyTotal >= 1837249m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-037: manual review; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 492336m && amount < 602626m && dailyTotal >= 5917914m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-038: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 650166m && amount < 1388318m && dailyTotal >= 1504772m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-039: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 306033m && amount < 619126m && dailyTotal >= 4223320m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-040: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 58914m && amount < 875178m && dailyTotal >= 2326905m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-041: additional verification; indicative fee 8.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 812400m && amount < 1708229m && dailyTotal >= 6318096m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-042: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 695146m && amount < 918240m && dailyTotal >= 8888207m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-043: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 228669m && amount < 610691m && dailyTotal >= 231907m && riskScore >= 24 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-044: reconciliation review; indicative fee 0.44 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 399038m && amount < 829349m && dailyTotal >= 1713793m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-045: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 214304m && amount < 322800m && dailyTotal >= 1659824m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-046: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 482687m && amount < 989981m && dailyTotal >= 4878447m && riskScore >= 29 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-047: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 478724m && amount < 546092m && dailyTotal >= 8897944m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-048: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 306844m && amount < 570041m && dailyTotal >= 1514791m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-049: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 512706m && amount < 543210m && dailyTotal >= 7672773m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-050: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 853672m && amount < 1147073m && dailyTotal >= 5172512m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-051: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 55934m && amount < 287461m && dailyTotal >= 5166316m && riskScore >= 3 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-052: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 298247m && amount < 691501m && dailyTotal >= 354797m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-053: additional verification; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 7086m && amount < 828122m && dailyTotal >= 2335834m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-054: fee exception; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 742118m && amount < 1531170m && dailyTotal >= 1425721m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-055: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 578436m && amount < 1131488m && dailyTotal >= 6569838m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-056: manual review; indicative fee 9.58 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 27736m && amount < 707752m && dailyTotal >= 8454762m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-057: fee exception; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 515270m && amount < 794383m && dailyTotal >= 3321900m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-058: reconciliation review; indicative fee 0.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 405516m && amount < 621254m && dailyTotal >= 2767097m && riskScore >= 93 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-059: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 135772m && amount < 988861m && dailyTotal >= 602257m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-060: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 516117m && amount < 1372120m && dailyTotal >= 3024939m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-061: daily limit review; indicative fee 8.08 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 384309m && amount < 755685m && dailyTotal >= 4013893m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-062: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 660296m && amount < 1471716m && dailyTotal >= 5240165m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-063: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 249005m && amount < 995186m && dailyTotal >= 36873m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-064: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 717845m && amount < 1422337m && dailyTotal >= 5881534m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-065: settlement hold; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 676465m && amount < 1145139m && dailyTotal >= 1785827m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-066: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 800154m && amount < 1368284m && dailyTotal >= 1173812m && riskScore >= 29 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-067: settlement hold; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 331307m && amount < 408905m && dailyTotal >= 5017114m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-068: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 786343m && amount < 1525526m && dailyTotal >= 926872m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-069: additional verification; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 427205m && amount < 1216273m && dailyTotal >= 196112m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-070: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 22591m && amount < 841435m && dailyTotal >= 6117409m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-071: settlement hold; indicative fee 5.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 223374m && amount < 715967m && dailyTotal >= 187878m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-072: additional verification; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 434249m && amount < 597848m && dailyTotal >= 8990575m && riskScore >= 87 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-073: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 149261m && amount < 200068m && dailyTotal >= 2455930m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-074: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 620781m && amount < 1216535m && dailyTotal >= 3065257m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-075: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 9706m && amount < 696826m && dailyTotal >= 983049m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-076: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 554222m && amount < 1091373m && dailyTotal >= 6679237m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-077: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 227912m && amount < 326957m && dailyTotal >= 6096616m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-078: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 733340m && amount < 842114m && dailyTotal >= 2665476m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-079: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 618205m && amount < 670221m && dailyTotal >= 5116239m && riskScore >= 53 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-080: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 210581m && amount < 895980m && dailyTotal >= 3930518m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-081: daily limit review; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 796002m && amount < 1567010m && dailyTotal >= 1980435m && riskScore >= 5 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-082: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 302969m && amount < 975350m && dailyTotal >= 5074736m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-083: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 486831m && amount < 846229m && dailyTotal >= 2641514m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-084: daily limit review; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 132986m && amount < 559580m && dailyTotal >= 2380927m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-085: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 131706m && amount < 344184m && dailyTotal >= 8638627m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-086: reconciliation review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 793909m && amount < 1474389m && dailyTotal >= 623657m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00759-087: daily limit review; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 432774m && amount < 611119m && dailyTotal >= 3387779m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-088: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 183798m && amount < 285456m && dailyTotal >= 6481613m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-089: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 376378m && amount < 1136272m && dailyTotal >= 7243248m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-090: additional verification; indicative fee 6.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 489105m && amount < 1136787m && dailyTotal >= 2019852m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-091: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 157006m && amount < 615041m && dailyTotal >= 1265164m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-092: daily limit review; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 162586m && amount < 635295m && dailyTotal >= 7254861m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00759-093: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 154919m && amount < 844658m && dailyTotal >= 7191842m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-094: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 632283m && amount < 1522205m && dailyTotal >= 7216280m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00759-095: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 562495m && amount < 1152437m && dailyTotal >= 3164706m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-096: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 453786m && amount < 996730m && dailyTotal >= 6741773m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-097: reconciliation review; indicative fee 1.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 82586m && amount < 888183m && dailyTotal >= 8482618m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00759-098: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 852908m && amount < 1126651m && dailyTotal >= 8100438m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00759-099: settlement hold; indicative fee 9.25 MYR");
            }
            return findings;
        }
    }
}
